using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartPurchase.Data;
using SmartPurchase.Models;

namespace SmartPurchase.Controllers
{
    // فضاء الإدارة: تسيير الأقسام والميزانيات السنوية (للمدير فقط)
    [Authorize(Roles = "Administrateur")]
    public class ServicesController : Controller
    {
        private readonly AppDbContext _context;

        public ServicesController(AppDbContext context)
        {
            _context = context;
        }

        // 1. عرض لائحة الأقسام مع عدد الموظفين فكل قسم
        public async Task<IActionResult> Index()
        {
            var services = await _context.Services
                .AsNoTracking()
                .Include(s => s.Utilisateurs)
                .OrderBy(s => s.Nom)
                .ToListAsync();

            return View(services);
        }

        // 2. فتح صفحة إضافة قسم جديد (GET)
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // 3. حفظ قسم جديد فـ قاعدة البيانات (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Service model)
        {
            model.Nom = model.Nom.Trim();

            if (model.BudgetAnnuel < 0)
                ModelState.AddModelError(nameof(model.BudgetAnnuel), "Le budget annuel ne peut pas être négatif.");

            if (await _context.Services.AnyAsync(s => s.Nom.ToLower() == model.Nom.ToLower()))
                ModelState.AddModelError(nameof(model.Nom), "Un service avec ce nom existe déjà.");

            if (!ModelState.IsValid)
                return View(model);

            _context.Services.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Le service « {model.Nom} » a été ajouté avec succès.";
            return RedirectToAction(nameof(Index));
        }

        // 4. فتح صفحة تعديل قسم وميزانيته (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null)
                return NotFound();

            return View(service);
        }

        // 5. حفظ التعديلات (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Service model)
        {
            if (id != model.Id)
                return NotFound();

            model.Nom = model.Nom.Trim();

            if (model.BudgetAnnuel < 0)
                ModelState.AddModelError(nameof(model.BudgetAnnuel), "Le budget annuel ne peut pas être négatif.");

            if (await _context.Services.AnyAsync(s => s.Nom.ToLower() == model.Nom.ToLower() && s.Id != id))
                ModelState.AddModelError(nameof(model.Nom), "Un autre service utilise déjà ce nom.");

            if (!ModelState.IsValid)
                return View(model);

            var service = await _context.Services.FindAsync(id);
            if (service == null)
                return NotFound();

            service.Nom = model.Nom;
            service.BudgetAnnuel = model.BudgetAnnuel;

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Le service « {service.Nom} » a été mis à jour.";
            return RedirectToAction(nameof(Index));
        }

        // 6. حذف قسم (ممنوع إذا كان مرتبط بمستخدمين لحماية DeleteBehavior.Restrict)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var service = await _context.Services
                .Include(s => s.Utilisateurs)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (service == null)
                return NotFound();

            if (service.Utilisateurs.Any())
            {
                TempData["Error"] = $"Impossible de supprimer le service « {service.Nom} » car {service.Utilisateurs.Count} utilisateur(s) y sont rattachés.";
                return RedirectToAction(nameof(Index));
            }

            _context.Services.Remove(service);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Le service « {service.Nom} » a été supprimé.";
            return RedirectToAction(nameof(Index));
        }
    }
}
