using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartPurchase.Data;
using SmartPurchase.Models;

namespace SmartPurchase.Controllers
{
    [Authorize(Roles = "Administrateur")]
    public class CategoriesController : Controller
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        // 1. عرض الفئات مع عدد المنتجات فكل فئة
        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories
                .AsNoTracking()
                .Include(c => c.Produits)
                .OrderBy(c => c.Libelle)
                .ToListAsync();

            return View(categories);
        }

        // 2. فتح صفحة إضافة فئة (GET)
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // 3. حفظ الفئة الجديدة (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Categorie model)
        {
            model.Libelle = model.Libelle.Trim();

            if (await _context.Categories.AnyAsync(c => c.Libelle.ToLower() == model.Libelle.ToLower()))
                ModelState.AddModelError(nameof(model.Libelle), "Cette catégorie existe déjà.");

            if (!ModelState.IsValid)
                return View(model);

            _context.Categories.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"La catégorie « {model.Libelle} » a été ajoutée.";
            return RedirectToAction(nameof(Index));
        }

        // 4. فتح صفحة تعديل فئة (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var categorie = await _context.Categories.FindAsync(id);
            if (categorie == null)
                return NotFound();

            return View(categorie);
        }

        // 5. حفظ التعديل (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Categorie model)
        {
            if (id != model.Id)
                return NotFound();

            model.Libelle = model.Libelle.Trim();

            if (await _context.Categories.AnyAsync(c => c.Libelle.ToLower() == model.Libelle.ToLower() && c.Id != id))
                ModelState.AddModelError(nameof(model.Libelle), "Une autre catégorie porte déjà ce nom.");

            if (!ModelState.IsValid)
                return View(model);

            var categorie = await _context.Categories.FindAsync(id);
            if (categorie == null)
                return NotFound();

            categorie.Libelle = model.Libelle;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"La catégorie « {categorie.Libelle} » a été mise à jour.";
            return RedirectToAction(nameof(Index));
        }

        // 6. حذف فئة (ممنوع إذا كانت تحتوي على منتجات)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var categorie = await _context.Categories
                .Include(c => c.Produits)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categorie == null)
                return NotFound();

            if (categorie.Produits.Any())
            {
                TempData["Error"] = $"Impossible de supprimer « {categorie.Libelle} » car elle contient {categorie.Produits.Count} produit(s).";
                return RedirectToAction(nameof(Index));
            }

            _context.Categories.Remove(categorie);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"La catégorie « {categorie.Libelle} » a été supprimée.";
            return RedirectToAction(nameof(Index));
        }
    }
}