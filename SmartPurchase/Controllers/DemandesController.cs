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

            return View(demande);
        }
    }
}