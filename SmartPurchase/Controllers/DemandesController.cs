using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartPurchase.Data;
using SmartPurchase.Exceptions;
using SmartPurchase.Models;

namespace SmartPurchase.Controllers
{
    [Authorize]
    public class DemandesController : Controller
    {
        private readonly AppDbContext _context;

        public DemandesController(AppDbContext context)
        {
            _context = context;
        }

        // دالة صغيرة كتجيب رقم Id ديال المستخدم اللي مكونيكتي دابا
        private int GetCurrentUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        // 1. صفحة الموظف: كتشوف غير الطلبات اللي صاوبهم هو
        [Authorize(Roles = "Employe")]
        public async Task<IActionResult> MesDemandes()
        {
            int userId = GetCurrentUserId();

            var demandes = await _context.DemandesAchat
                .Where(d => d.EmployeId == userId)
                .Include(d => d.Lignes)
                    .ThenInclude(l => l.Produit)
                .OrderByDescending(d => d.DateDemande)
                .ToListAsync();

            return View(demandes);
        }

        // 2. فتح صفحة إنشاء طلب شراء جديد (GET)
        [Authorize(Roles = "Employe")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Produits = await _context.Produits.OrderBy(p => p.Designation).ToListAsync();
            return View();
        }

        // 3. استقبال وحفظ الطلب الجديد فـ قاعدة البيانات (POST)
        [Authorize(Roles = "Employe")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string motif, string priorite, int[] produitIds, int[] quantites)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(motif))
                    throw new Exception("Le motif de la demande est obligatoire.");

                if (produitIds == null || produitIds.Length == 0)
                    throw new Exception("Veuillez ajouter au moins un produit.");

                // كنسجلو الطلب الرئيسي مع قيم السيستيم الأوتوماتيكية
                var demande = new DemandeAchat
                {
                    Reference = $"DA-{DateTime.Now:yyyyMMdd-HHmmss}",
                    DateDemande = DateTime.Now,
                    Motif = motif.Trim(),
                    Priorite = string.IsNullOrWhiteSpace(priorite) ? "Normale" : priorite,
                    Statut = "En attente",
                    EmployeId = GetCurrentUserId()
                };

                // كنزيدو السطور (المنتجات والكميات) بحلقة for بسيطة
                for (int i = 0; i < produitIds.Length; i++)
                {
                    if (quantites[i] <= 0)
                        throw new QuantiteInvalideException();

                    demande.Lignes.Add(new LigneDemande
                    {
                        ProduitId = produitIds[i],
                        QuantiteDemandee = quantites[i]
                    });
                }

                _context.DemandesAchat.Add(demande);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Votre demande d'achat a été envoyée avec succès !";
                return RedirectToAction(nameof(MesDemandes));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.Produits = await _context.Produits.OrderBy(p => p.Designation).ToListAsync();
                return View();
            }
        }

        // 4. عرض تفاصيل طلب واحد
        public async Task<IActionResult> Details(int id)
        {
            var demande = await _context.DemandesAchat
                .Include(d => d.Employe)
                    .ThenInclude(e => e!.Service)
                .Include(d => d.Responsable)
                .Include(d => d.Lignes)
                    .ThenInclude(l => l.Produit)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (demande == null)
                return NotFound();

            // حماية: الموظف ما يقدرش يطل على طلبات موظف آخر
            if (User.IsInRole("Employe") && demande.EmployeId != GetCurrentUserId())
                return Forbid();

            // حماية: المسؤول يشوف غير طلبات القسم ديالو فقط
            if (User.IsInRole("Responsable"))
            {
                var respServiceId = await GetCurrentUserServiceIdAsync();
                if (demande.Employe?.ServiceId != respServiceId)
                    return Forbid();
            }

            return View(demande);
        }

        private async Task<int?> GetCurrentUserServiceIdAsync()
        {
            return await _context.Utilisateurs
                .Where(u => u.Id == GetCurrentUserId())
                .Select(u => u.ServiceId)
                .FirstOrDefaultAsync();
        }

        private async Task<(DemandeAchat? Demande, IActionResult? ErrorResult)> GetDemandeForResponsableAsync(int id)
        {
            var demande = await _context.DemandesAchat
                .Include(d => d.Employe)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (demande == null)
                return (null, NotFound());

            var respServiceId = await GetCurrentUserServiceIdAsync();
            if (demande.Employe?.ServiceId != respServiceId)
                return (null, Forbid());

            return (demande, null);
        }

        // 5. صفحة المسؤول: عرض طلبات القسم ديالو للموافقة أو الرفض
        [Authorize(Roles = "Responsable")]
        [HttpGet]
        public async Task<IActionResult> AValider()
        {
            int userId = GetCurrentUserId();
            var responsable = await _context.Utilisateurs
                .Include(u => u.Service)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (responsable?.ServiceId == null)
                return Forbid();

            var demandesService = await _context.DemandesAchat
                .Where(d => d.Employe != null && d.Employe.ServiceId == responsable.ServiceId)
                .Include(d => d.Employe)
                .Include(d => d.Responsable)
                .Include(d => d.Lignes)
                    .ThenInclude(l => l.Produit)
                .OrderBy(d => d.Statut == "En attente" ? 0 : 1)
                .ThenByDescending(d => d.DateDemande)
                .ToListAsync();

            ViewBag.ServiceNom = responsable.Service?.Nom ?? "-";
            ViewBag.BudgetAnnuel = responsable.Service?.BudgetAnnuel ?? 0m;
            ViewBag.BudgetEngage = demandesService
                .Where(d => d.Statut == "Validée" || d.Statut == "Commandée" || d.Statut == "Terminée")
                .Sum(d => d.CalculerMontantEstime());

            return View(demandesService);
        }

        // 6. موافقة المسؤول على طلب شراء
        [Authorize(Roles = "Responsable")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Valider(int id)
        {
            var (demande, error) = await GetDemandeForResponsableAsync(id);
            if (error != null) return error;

            try
            {
                demande!.Valider(GetCurrentUserId());
                await _context.SaveChangesAsync();
                TempData["Success"] = $"La demande {demande.Reference} a été validée avec succès.";
            }
            catch (DemandeDejaTraiteeException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(AValider));
        }

        // 7. رفض المسؤول لطلب شراء مع سبب الرفض الإجباري
        [Authorize(Roles = "Responsable")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Refuser(int id, string motifRefus)
        {
            if (string.IsNullOrWhiteSpace(motifRefus))
            {
                TempData["Error"] = "Le motif du refus est obligatoire.";
                return RedirectToAction(nameof(AValider));
            }

            var (demande, error) = await GetDemandeForResponsableAsync(id);
            if (error != null) return error;

            try
            {
                demande!.Refuser(GetCurrentUserId(), motifRefus.Trim());
                await _context.SaveChangesAsync();
                TempData["Success"] = $"La demande {demande.Reference} a été refusée.";
            }
            catch (DemandeDejaTraiteeException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(AValider));
        }
    }
}