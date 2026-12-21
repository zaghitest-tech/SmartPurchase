using System.ComponentModel.DataAnnotations.Schema;

namespace SmartPurchase.Models
{
    // كيمثل عرض الثمن ومدة التوصيل اللي كيعطيها مورد معيّن لمنتوج معيّن
    public class TarifFournisseur
    {
        public int Id { get; set; }

        // المفتاح الأجنبي: شكون هاد المورد؟
        public int FournisseurId { get; set; }
        public Fournisseur? Fournisseur { get; set; }

        // المفتاح الأجنبي: أشمن منتوج؟
        public int ProduitId { get; set; }
        public Produit? Produit { get; set; }

        // ثمن الوحدة اللي كيقترحو هاد المورد (بـ 2 أرقام مورا الفاصلة)
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixUnitaire { get; set; }

        // مدة التوصيل بالأيام (القيمة الافتراضية: 3 أيام)
        public int DelaiLivraisonJours { get; set; } = 3;
    }
}