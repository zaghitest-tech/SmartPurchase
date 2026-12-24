using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmartPurchase.Data;
using SmartPurchase.Models;

namespace SmartPurchase.Controllers
{
    [Authorize(Roles = "AgentAchat")]
    public class FournisseursController : Controller
    {
        private readonly AppDbContext _context;

        public FournisseursController(AppDbContext context)
        {
            _context = context;
        }

        // 1. عرض لائحة الموردين مع عدد العروض المسجلة لكل مورد
        public async Task<IActionResult> Index()
        {
            var fournisseurs = await _context.Fournisseurs
                .AsNoTracking()
                .Include(f => f.Tarifs)
                .OrderBy(f => f.Nom)
                .ToListAsync();

            return View(fournisseurs);
        }

        // 2. فتح صفحة إضافة مورد جديد (GET)
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // 3. حفظ مورد جديد (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Fournisseur model)
        {
            model.Nom = model.Nom.Trim();
            model.Telephone = model.Telephone.Trim();
            model.Email = model.Email.Trim();
            model.Adresse = model.Adresse.Trim();

            if (await _context.Fournisseurs.AnyAsync(f => f.Nom.ToLower() == model.Nom.ToLower()))
                ModelState.AddModelError(nameof(model.Nom), "Un fournisseur avec ce nom existe déjà.");

            if (!ModelState.IsValid)
                return View(model);

            _context.Fournisseurs.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Le fournisseur « {model.Nom} » a été ajouté.";
            return RedirectToAction(nameof(Index));
        }

        // 4. فتح صفحة تعديل مورد (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var fournisseur = await _context.Fournisseurs.FindAsync(id);
            if (fournisseur == null)
                return NotFound();

            return View(fournisseur);
        }

        // 5. حفظ التعديل (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Fournisseur model)
        {
            if (id != model.Id)
                return NotFound();

            model.Nom = model.Nom.Trim();
            model.Telephone = model.Telephone.Trim();
            model.Email = model.Email.Trim();
            model.Adresse = model.Adresse.Trim();

            if (await _context.Fournisseurs.AnyAsync(f => f.Nom.ToLower() == model.Nom.ToLower() && f.Id != id))
                ModelState.AddModelError(nameof(model.Nom), "Un autre fournisseur utilise déjà ce nom.");

            if (!ModelState.IsValid)
                return View(model);

            var fournisseur = await _context.Fournisseurs.FindAsync(id);
            if (fournisseur == null)
                return NotFound();

            fournisseur.Nom = model.Nom;
            fournisseur.Telephone = model.Telephone;
            fournisseur.Email = model.Email;
            fournisseur.Adresse = model.Adresse;

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Le fournisseur « {fournisseur.Nom} » a été mis à jour.";
            return RedirectToAction(nameof(Index));
        }

        // 6. حذف مورد (ممنوع إذا كان مربوط بأوامر شراء)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var fournisseur = await _context.Fournisseurs
                .Include(f => f.Tarifs)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (fournisseur == null)
                return NotFound();

            if (await _context.Commandes.AnyAsync(c => c.FournisseurId == id))
            {
                TempData["Error"] = $"Impossible de supprimer « {fournisseur.Nom} » car il est lié à des commandes.";
                return RedirectToAction(nameof(Index));
            }

            if (fournisseur.Tarifs.Any())
                _context.TarifsFournisseurs.RemoveRange(fournisseur.Tarifs);

            _context.Fournisseurs.Remove(fournisseur);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Le fournisseur « {fournisseur.Nom} » a été supprimé.";
            return RedirectToAction(nameof(Index));
        }

        // 7. عرض وتسيير أثمنة المنتجات عند مورد معيّن
        [HttpGet]
        public async Task<IActionResult> Tarifs(int id)
        {
            var fournisseur = await _context.Fournisseurs
                .Include(f => f.Tarifs)
                    .ThenInclude(t => t.Produit)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (fournisseur == null)
                return NotFound();

            var produits = await _context.Produits.OrderBy(p => p.Designation).ToListAsync();
            ViewBag.Produits = new SelectList(produits, nameof(Produit.Id), nameof(Produit.Designation));

            return View(fournisseur);
        }

        // 8. إضافة أو تحديث ثمن منتوج عند مورد (بدون تكرار نفس المنتوج للمورد)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AjouterTarif(int fournisseurId, int produitId, decimal prixUnitaire, int delaiLivraisonJours)
        {
            if (prixUnitaire <= 0 || delaiLivraisonJours < 1)
            {
                TempData["Error"] = "Le prix unitaire doit être > 0 et le délai d'au moins 1 jour.";
                return RedirectToAction(nameof(Tarifs), new { id = fournisseurId });
            }

            var existant = await _context.TarifsFournisseurs
                .FirstOrDefaultAsync(t => t.FournisseurId == fournisseurId && t.ProduitId == produitId);

            if (existant != null)
            {
                existant.PrixUnitaire = prixUnitaire;
                existant.DelaiLivraisonJours = delaiLivraisonJours;
                TempData["Success"] = "Le tarif existant a été mis à jour.";
            }
            else
            {
                _context.TarifsFournisseurs.Add(new TarifFournisseur
                {
                    FournisseurId = fournisseurId,
                    ProduitId = produitId,
                    PrixUnitaire = prixUnitaire,
                    DelaiLivraisonJours = delaiLivraisonJours
                });
                TempData["Success"] = "Le nouveau tarif a été ajouté.";
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Tarifs), new { id = fournisseurId });
        }

        // 9. حذف تسعيرة من عند المورد
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SupprimerTarif(int id)
        {
            var tarif = await _context.TarifsFournisseurs.FindAsync(id);
            if (tarif == null)
                return NotFound();

            int fournisseurId = tarif.FournisseurId;
            _context.TarifsFournisseurs.Remove(tarif);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Tarif supprimé.";
            return RedirectToAction(nameof(Tarifs), new { id = fournisseurId });
        }
    }
}