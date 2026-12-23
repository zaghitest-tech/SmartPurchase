using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmartPurchase.Data;
using SmartPurchase.Models;

namespace SmartPurchase.Controllers
{
    [Authorize(Roles = "Administrateur")]
    public class UtilisateursController : Controller
    {
        private readonly AppDbContext _context;

        public UtilisateursController(AppDbContext context)
        {
            _context = context;
        }

        // 1. عرض لائحة جميع المستخدمين
        public async Task<IActionResult> Index()
        {
            var utilisateurs = await _context.Utilisateurs
                .AsNoTracking()
                .Include(u => u.Service)
                .OrderBy(u => u.Nom)
                .ThenBy(u => u.Prenom)
                .ToListAsync();

            return View(utilisateurs);
        }

        // 2. فتح صفحة إنشاء مستخدم جديد (GET)
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await ChargerListesAsync();
            return View(new UtilisateurFormViewModel());
        }

        // 3. حفظ مستخدم جديد مع تشفير كلمة السر (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UtilisateurFormViewModel model)
        {
            model.Email = model.Email.Trim();
            model.Nom = model.Nom.Trim();
            model.Prenom = model.Prenom.Trim();

            if (string.IsNullOrWhiteSpace(model.MotDePasse))
                ModelState.AddModelError(nameof(model.MotDePasse), "Le mot de passe est obligatoire.");

            if ((model.Role == "Employe" || model.Role == "Responsable") && !model.ServiceId.HasValue)
                ModelState.AddModelError(nameof(model.ServiceId), "Le service est obligatoire pour ce rôle.");

            if (await _context.Utilisateurs.AnyAsync(u => u.Email.ToLower() == model.Email.ToLower()))
                ModelState.AddModelError(nameof(model.Email), "Cet email est déjà utilisé.");

            if (!ModelState.IsValid)
            {
                await ChargerListesAsync(model.ServiceId);
                return View(model);
            }

            Utilisateur user = model.Role switch
            {
                "Employe" => new Employe { Poste = string.IsNullOrWhiteSpace(model.Poste) ? "Employé" : model.Poste.Trim() },
                "Responsable" => new Responsable(),
                "AgentAchat" => new AgentAchat(),
                "Administrateur" => new Administrateur(),
                _ => throw new ArgumentException("Rôle invalide.")
            };

            user.Nom = model.Nom;
            user.Prenom = model.Prenom;
            user.Email = model.Email;
            user.ServiceId = model.ServiceId;
            user.Actif = model.Actif;

            var hasher = new PasswordHasher<Utilisateur>();
            user.MotDePasseHash = hasher.HashPassword(user, model.MotDePasse!);

            _context.Utilisateurs.Add(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Le compte de « {user.NomComplet} » a été créé avec succès.";
            return RedirectToAction(nameof(Index));
        }

        // 4. فتح صفحة تعديل مستخدم (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _context.Utilisateurs.FindAsync(id);
            if (user == null)
                return NotFound();

            var vm = new UtilisateurFormViewModel
            {
                Id = user.Id,
                Nom = user.Nom,
                Prenom = user.Prenom,
                Email = user.Email,
                Role = user.Role,
                ServiceId = user.ServiceId,
                Poste = (user as Employe)?.Poste,
                Actif = user.Actif
            };

            await ChargerListesAsync(user.ServiceId);
            return View(vm);
        }

        // 5. حفظ تعديلات المستخدم (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UtilisateurFormViewModel model)
        {
            if (id != model.Id)
                return NotFound();

            var user = await _context.Utilisateurs.FindAsync(id);
            if (user == null)
                return NotFound();

            model.Role = user.Role;
            model.Email = model.Email.Trim();
            model.Nom = model.Nom.Trim();
            model.Prenom = model.Prenom.Trim();

            int currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (user.Id == currentUserId && !model.Actif)
                ModelState.AddModelError(nameof(model.Actif), "Vous ne pouvez pas désactiver votre propre compte.");

            if ((user.Role == "Employe" || user.Role == "Responsable") && !model.ServiceId.HasValue)
                ModelState.AddModelError(nameof(model.ServiceId), "Le service est obligatoire pour ce rôle.");

            if (await _context.Utilisateurs.AnyAsync(u => u.Email.ToLower() == model.Email.ToLower() && u.Id != id))
                ModelState.AddModelError(nameof(model.Email), "Un autre compte utilise déjà cet email.");

            if (!ModelState.IsValid)
            {
                await ChargerListesAsync(model.ServiceId);
                return View(model);
            }

            user.Nom = model.Nom;
            user.Prenom = model.Prenom;
            user.Email = model.Email;
            user.ServiceId = model.ServiceId;
            user.Actif = model.Actif;

            if (user is Employe employe)
                employe.Poste = string.IsNullOrWhiteSpace(model.Poste) ? "Employé" : model.Poste.Trim();

            if (!string.IsNullOrWhiteSpace(model.MotDePasse))
            {
                var hasher = new PasswordHasher<Utilisateur>();
                user.MotDePasseHash = hasher.HashPassword(user, model.MotDePasse);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Le compte de « {user.NomComplet} » a été mis à jour.";
            return RedirectToAction(nameof(Index));
        }

        // 6. تفعيل أو تعطيل حساب مستخدم (عوض الحذف للحفاظ على التاريخ)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActif(int id)
        {
            int currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (id == currentUserId)
            {
                TempData["Error"] = "Vous ne pouvez pas désactiver votre propre compte administrateur.";
                return RedirectToAction(nameof(Index));
            }

            var user = await _context.Utilisateurs.FindAsync(id);
            if (user == null)
                return NotFound();

            user.Actif = !user.Actif;
            await _context.SaveChangesAsync();

            TempData["Success"] = user.Actif
                ? $"Le compte de « {user.NomComplet} » a été réactivé."
                : $"Le compte de « {user.NomComplet} » a été désactivé.";

            return RedirectToAction(nameof(Index));
        }

        private async Task ChargerListesAsync(int? selectedServiceId = null)
        {
            var services = await _context.Services.OrderBy(s => s.Nom).ToListAsync();
            ViewBag.Services = new SelectList(services, nameof(Service.Id), nameof(Service.Nom), selectedServiceId);
        }
    }
}