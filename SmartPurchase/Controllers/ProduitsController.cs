using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmartPurchase.Data;
using SmartPurchase.Models;

namespace SmartPurchase.Controllers
{
    [Authorize(Roles = "Administrateur")]
    public class ProduitsController : Controller
    {
        private readonly AppDbContext _context;

        public ProduitsController(AppDbContext context)
        {
            _context = context;
        }

        // 1. عرض جميع المنتجات مع الفئة ديالهم والمخزون الحالي
        public async Task<IActionResult> Index()
        {
            var produits = await _context.Produits
                .AsNoTracking()
                .Include(p => p.Categorie)
                .Include(p => p.Stock)
                .OrderBy(p => p.Designation)
                .ToListAsync();

            return View(produits);
        }

        // 2. فتح صفحة إضافة منتوج جديد (GET)
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await ChargerCategoriesAsync();
            return View();
        }

        // 3. حفظ منتوج جديد مع إنشاء السطر ديالو فـ Stock أوتوماتيكياً (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Produit model, int quantiteInitiale = 0, int seuilAlerte = 5)
        {
            model.Reference = model.Reference.Trim().ToUpper();
            model.Designation = model.Designation.Trim();

            if (model.PrixEstimatif <= 0)
                ModelState.AddModelError(nameof(model.PrixEstimatif), "Le prix estimatif doit être supérieur à zéro.");

            if (quantiteInitiale < 0 || seuilAlerte < 0)
                ModelState.AddModelError(string.Empty, "Les valeurs de stock ne peuvent pas être négatives.");

            if (await _context.Produits.AnyAsync(p => p.Reference == model.Reference))
                ModelState.AddModelError(nameof(model.Reference), "Cette référence produit existe déjà.");

            if (!ModelState.IsValid)
            {
                await ChargerCategoriesAsync(model.CategorieId);
                return View(model);
            }

            // قاعدة مهنية: كل منتوج جديد كيتكريا معاه السطر ديالو فـ جدول Stock
            model.Stock = new Stock
            {
                QuantiteDisponible = quantiteInitiale,
                SeuilAlerte = seuilAlerte,
                DateDerniereMaj = DateTime.Now
            };

            _context.Produits.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Le produit « {model.Designation} » a été ajouté.";
            return RedirectToAction(nameof(Index));
        }

        // 4. فتح صفحة تعديل منتوج (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var produit = await _context.Produits.FindAsync(id);
            if (produit == null)
                return NotFound();

            await ChargerCategoriesAsync(produit.CategorieId);
            return View(produit);
        }

        // 5. حفظ تعديلات المنتوج (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Produit model)
        {
            if (id != model.Id)
                return NotFound();

            model.Reference = model.Reference.Trim().ToUpper();
            model.Designation = model.Designation.Trim();

            if (model.PrixEstimatif <= 0)
                ModelState.AddModelError(nameof(model.PrixEstimatif), "Le prix estimatif doit être supérieur à zéro.");

            if (await _context.Produits.AnyAsync(p => p.Reference == model.Reference && p.Id != id))
                ModelState.AddModelError(nameof(model.Reference), "Un autre produit utilise déjà cette référence.");

            if (!ModelState.IsValid)
            {
                await ChargerCategoriesAsync(model.CategorieId);
                return View(model);
            }

            var produit = await _context.Produits.FindAsync(id);
            if (produit == null)
                return NotFound();

            produit.Reference = model.Reference;
            produit.Designation = model.Designation;
            produit.PrixEstimatif = model.PrixEstimatif;
            produit.CategorieId = model.CategorieId;

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Le produit « {produit.Designation} » a été mis à jour.";
            return RedirectToAction(nameof(Index));
        }

        // 6. حذف منتوج (ممنوع إذا كان مستعمل فـ طلب، أمر شراء، أو تسعيرة مورد)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var produit = await _context.Produits.FindAsync(id);
            if (produit == null)
                return NotFound();

            bool estUtilise = await _context.LignesDemande.AnyAsync(l => l.ProduitId == id)
                           || await _context.LignesCommande.AnyAsync(l => l.ProduitId == id)
                           || await _context.LignesReception.AnyAsync(l => l.ProduitId == id)
                           || await _context.TarifsFournisseurs.AnyAsync(t => t.ProduitId == id);

            if (estUtilise)
            {
                TempData["Error"] = $"Impossible de supprimer « {produit.Designation} » car il est déjà utilisé dans des demandes, commandes ou tarifs.";
                return RedirectToAction(nameof(Index));
            }

            _context.Produits.Remove(produit);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Le produit « {produit.Designation} » a été supprimé.";
            return RedirectToAction(nameof(Index));
        }

        private async Task ChargerCategoriesAsync(int? selectedId = null)
        {
            var categories = await _context.Categories.OrderBy(c => c.Libelle).ToListAsync();
            ViewBag.Categories = new SelectList(categories, nameof(Categorie.Id), nameof(Categorie.Libelle), selectedId);
        }
    }
}