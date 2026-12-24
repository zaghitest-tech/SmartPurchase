using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartPurchase.Data;
using SmartPurchase.Exceptions;
using SmartPurchase.Models;

namespace SmartPurchase.Controllers
{
    [Authorize(Roles = "AgentAchat")]
    public class ReceptionsController : Controller
    {
        private readonly AppDbContext _context;

        public ReceptionsController(AppDbContext context)
        {
            _context = context;
        }

        // 1. عرض أوامر الشراء المنتظرة للتسليم + لائحة وصولات الاستلام المسجلة
        public async Task<IActionResult> Index()
        {
            ViewBag.CommandesEnAttente = await _context.Commandes
                .AsNoTracking()
                .Where(c => c.Statut != "Livrée" && c.Statut != "Annulée")
                .Include(c => c.Fournisseur)
                .Include(c => c.DemandeAchat)
                .Include(c => c.Lignes)
                .Include(c => c.Receptions)
                    .ThenInclude(r => r.Lignes)
                .OrderBy(c => c.DateCommande)
                .ToListAsync();

            var receptions = await _context.Receptions
                .AsNoTracking()
                .Include(r => r.Commande)
                    .ThenInclude(c => c!.Fournisseur)
                .Include(r => r.AgentAchat)
                .Include(r => r.Lignes)
                .OrderByDescending(r => r.DateReception)
                .ToListAsync();

            return View(receptions);
        }

        // 2. فتح صفحة تسجيل استلام لأمر شراء معيّن (GET)
        [HttpGet]
        public async Task<IActionResult> Create(int commandeId)
        {
            var commande = await _context.Commandes
                .Include(c => c.Fournisseur)
                .Include(c => c.DemandeAchat)
                .Include(c => c.Lignes)
                    .ThenInclude(l => l.Produit)
                .Include(c => c.Receptions)
                    .ThenInclude(r => r.Lignes)
                .FirstOrDefaultAsync(c => c.Id == commandeId);

            if (commande == null)
                return NotFound();

            var restes = CalculerRestesARecevoir(commande);
            if (restes.Values.All(r => r <= 0))
            {
                TempData["Error"] = "Cette commande a déjà été entièrement réceptionnée.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.RestesARecevoir = restes;
            return View(commande);
        }

        // 3. حفظ وصل الاستلام وتحديث المخزون وحالة الطلب (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int commandeId, string? observation, int[] produitIds, int[] quantitesRecues)
        {
            var commande = await _context.Commandes
                .Include(c => c.DemandeAchat)
                .Include(c => c.Lignes)
                .Include(c => c.Receptions)
                    .ThenInclude(r => r.Lignes)
                .FirstOrDefaultAsync(c => c.Id == commandeId);

            if (commande == null)
                return NotFound();

            try
            {
                if (produitIds == null || quantitesRecues == null || produitIds.Length == 0)
                    throw new QuantiteInvalideException("Aucune ligne à réceptionner.");

                var restes = CalculerRestesARecevoir(commande);

                var reception = new Reception
                {
                    NumeroReception = $"REC-{DateTime.Now:yyyyMMdd-HHmmss}",
                    DateReception = DateTime.Now,
                    Observation = string.IsNullOrWhiteSpace(observation) ? null : observation.Trim(),
                    CommandeId = commande.Id,
                    AgentAchatId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)
                };

                for (int i = 0; i < produitIds.Length; i++)
                {
                    int qteRecue = quantitesRecues[i];
                    if (qteRecue < 0)
                        throw new QuantiteInvalideException();

                    if (qteRecue == 0)
                        continue;

                    int produitId = produitIds[i];
                    int resteMax = restes.GetValueOrDefault(produitId);

                    // قاعدة مهنية: ممنوع استلام كمية تفوق الباقي من الأمر
                    if (qteRecue > resteMax)
                        throw new ReceptionDepasseCommandeException(
                            $"La quantité réceptionnée ({qteRecue}) dépasse le reste à recevoir ({resteMax}).");

                    reception.Lignes.Add(new LigneReception
                    {
                        ProduitId = produitId,
                        QuantiteRecue = qteRecue
                    });

                    // تحديث المخزون أوتوماتيكياً عبر دالة Stock.Ajouter()
                    var stock = await _context.Stocks.FirstOrDefaultAsync(s => s.ProduitId == produitId);
                    if (stock == null)
                    {
                        stock = new Stock { ProduitId = produitId, QuantiteDisponible = 0, SeuilAlerte = 5 };
                        _context.Stocks.Add(stock);
                    }
                    stock.Ajouter(qteRecue);

                    restes[produitId] = resteMax - qteRecue;
                }

                if (!reception.Lignes.Any())
                    throw new QuantiteInvalideException("Veuillez saisir au moins une quantité supérieure à zéro.");

                // تحديث حالة أمر الشراء والطلب الأصلي
                bool toutLivre = restes.Values.All(r => r <= 0);
                if (toutLivre)
                {
                    commande.Statut = "Livrée";
                    if (commande.DemandeAchat != null)
                        commande.DemandeAchat.Statut = "Terminée";
                }
                else
                {
                    commande.Statut = "Partiellement reçue";
                }

                _context.Receptions.Add(reception);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Réception {reception.NumeroReception} enregistrée et stock mis à jour !";
                return RedirectToAction(nameof(Details), new { id = reception.Id });
            }
            catch (Exception ex) when (ex is QuantiteInvalideException || ex is ReceptionDepasseCommandeException)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Create), new { commandeId });
            }
        }

        // 4. عرض تفاصيل وصل الاستلام
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var reception = await _context.Receptions
                .Include(r => r.Commande)
                    .ThenInclude(c => c!.Fournisseur)
                .Include(r => r.AgentAchat)
                .Include(r => r.Lignes)
                    .ThenInclude(l => l.Produit)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reception == null)
                return NotFound();

            return View(reception);
        }

        // 5. صفحة متابعة المخزون والتنبيه عند النقص (SeuilAlerte)
        [HttpGet]
        public async Task<IActionResult> Stock()
        {
            var stocks = await _context.Stocks
                .AsNoTracking()
                .Include(s => s.Produit)
                    .ThenInclude(p => p!.Categorie)
                .OrderBy(s => s.QuantiteDisponible <= s.SeuilAlerte ? 0 : 1)
                .ThenBy(s => s.Produit!.Designation)
                .ToListAsync();

            return View(stocks);
        }

        private static Dictionary<int, int> CalculerRestesARecevoir(Commande commande)
        {
            var dejaRecuParProduit = commande.Receptions
                .SelectMany(r => r.Lignes)
                .GroupBy(l => l.ProduitId)
                .ToDictionary(g => g.Key, g => g.Sum(l => l.QuantiteRecue));

            return commande.Lignes.ToDictionary(
                l => l.ProduitId,
                l => Math.Max(0, l.QuantiteCommandee - dejaRecuParProduit.GetValueOrDefault(l.ProduitId))
            );
        }
    }
}