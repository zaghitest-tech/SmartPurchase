using System.ComponentModel.DataAnnotations;

namespace SmartPurchase.Models
{
    // كيمثل فئات المنتجات (مثلاً: Matériel Informatique، Fournitures de bureau، Mobilier...)
    public class Categorie
    {
        // المفتاح الأساسي (Primary Key) فـ قاعدة البيانات
        public int Id { get; set; }

        // اسم الفئة: إجباري وما يفوتش 100 حرف
        [Required(ErrorMessage = "Le libellé de la catégorie est obligatoire.")]
        [StringLength(100)]
        public string Libelle { get; set; } = string.Empty;

        // علاقة 1..* : فئة وحدة تقدر تجمع بزاف د المنتجات (Collection)
        public ICollection<Produit> Produits { get; set; } = new List<Produit>();
    }
}