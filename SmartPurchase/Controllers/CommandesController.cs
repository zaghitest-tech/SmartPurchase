using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartPurchase.Data;
using SmartPurchase.Models;

namespace SmartPurchase.Controllers
{
    [Authorize(Roles = "AgentAchat")]
    public class CommandesController : Controller
    {
        private readonly AppDbContext _context;

        public CommandesController(AppDbContext context)
        {
            _context = context;
        }

        // 1. عرض الطلبات الموافق عليها (Validée) الجاهزة للشراء + لائحة أوامر الشراء الصادرة
        public async Task<IActionResult> Index()
        {
            ViewBag.DemandesValidees = await _context.DemandesAchat
                .AsNoTracking()
                .Where(d => d.Statut == "Validée")
                .Include(d => d.Employe)
                    .ThenInclude(e => e!.Service)
                .Include(d => d.Lignes)
                    .ThenInclude(l => l.Produit)
                .OrderByDescending(d => d.Priorite == "Urgente")
                .ThenBy(d => d.DateDemande)
                .ToListAsync();

            var commandes = await _context.Commandes
                .AsNoTracking()
                .Include(c => c.DemandeAchat)
                .Include(c => c.Fournisseur)
                .Include(c => c.AgentAchat)
                .Include(c => c.Lignes)
                .OrderByDescending(c => c.DateCommande)
                .ToListAsync();

            return View(commandes);
        }

        // 2. فتح صفحة إنشاء أمر شراء انطلاقاً من طلب شراء موافق عليه (GET)
        [HttpGet]
        public async Task<IActionResult> Create(int demandeId)
        {
            var demande = await _context.DemandesAchat
                .Include(d => d.Employe)
                    .ThenInclude(e => e!.Service)
                .Include(d => d.Lignes)
                    .ThenInclude(l => l.Produit)
                        .ThenInclude(p => p!.TarifsFournisseurs)
                            .ThenInclude(t => t.Fournisseur)
                .FirstOrDefaultAsync(d => d.Id == demandeId);

            if (demande == null)
                return NotFound();

            if (demande.Statut != "Validée")
            {
                TempData["Error"] = "Seule une demande au statut « Validée » peut être commandée.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Fournisseurs = await _context.Fournisseurs
                .AsNoTracking()
                .OrderBy(f => f.Nom)
                .ToListAsync();

            return View(demande);
        }

        // 3. حفظ أمر الشراء وتحويل حالة الطلب إلى Commandée (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            int demandeId,
            int fournisseurId,
            int[] produitIds,
            int[] quantites,
            decimal[] prixUnitaires)
        {
            var demande = await _context.DemandesAchat
                .FirstOrDefaultAsync(d => d.Id == demandeId);

            if (demande == null)
                return NotFound();

            // حماية العلاقة 1 -> 0..1 : طلب واحد يولّد أمر شراء واحد فقط
            bool dejaCommandee = await _context.Commandes.AnyAsync(c => c.DemandeAchatId == demandeId);
            if (demande.Statut != "Validée" || dejaCommandee)
            {
                TempData["Error"] = "Cette demande a déjà fait l'objet d'une commande ou n'est pas validée.";
                return RedirectToAction(nameof(Index));
            }

            if (fournisseurId <= 0 || produitIds == null || produitIds.Length == 0)
            {
                TempData["Error"] = "Veuillez sélectionner un fournisseur et des lignes valides.";
                return RedirectToAction(nameof(Create), new { demandeId });
            }

            var commande = new Commande
            {
                NumeroCommande = $"CMD-{DateTime.Now:yyyyMMdd-HHmmss}",
                DateCommande = DateTime.Now,
                Statut = "En cours",
                DemandeAchatId = demande.Id,
                AgentAchatId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
                FournisseurId = fournisseurId
            };

            for (int i = 0; i < produitIds.Length; i++)
            {
                if (quantites[i] <= 0 || prixUnitaires[i] <= 0)
                {
                    TempData["Error"] = "Les quantités et prix unitaires doivent être supérieurs à zéro.";
                    return RedirectToAction(nameof(Create), new { demandeId });
                }

                commande.Lignes.Add(new LigneCommande
                {
                    ProduitId = produitIds[i],
                    QuantiteCommandee = quantites[i],
                    PrixUnitaire = prixUnitaires[i]
                });
            }

            // حساب المجموع الإجمالي وتغيير حالة الطلب إلى Commandée
            commande.CalculerTotal();
            demande.Statut = "Commandée";

            _context.Commandes.Add(commande);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Le bon de commande {commande.NumeroCommande} a été créé avec succès.";
            return RedirectToAction(nameof(Details), new { id = commande.Id });
        }

        // 4. عرض تفاصيل أمر الشراء (Bon de commande)
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var commande = await _context.Commandes
                .Include(c => c.DemandeAchat)
                    .ThenInclude(d => d!.Employe)
                        .ThenInclude(e => e!.Service)
                .Include(c => c.Fournisseur)
                .Include(c => c.AgentAchat)
                .Include(c => c.Lignes)
                    .ThenInclude(l => l.Produit)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (commande == null)
                return NotFound();

            return View(commande);
        }
    }
}