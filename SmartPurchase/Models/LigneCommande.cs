using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartPurchase.Models
{
    // كيمثل سطر واحد وسط أمر الشراء (منتوج + الكمية المشتراة + الثمن الحقيقي من عند المورد)
    public class LigneCommande
    {
        public int Id { get; set; }

        // الكمية اللي شريناها من عند المورد (على الأقل 1)
        [Range(1, int.MaxValue, ErrorMessage = "La quantité commandée doit être au moins 1.")]
        public int QuantiteCommandee { get; set; }

        // الثمن الحقيقي للوحدة اللي شرينا بيه من المورد نهار الطلبية
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixUnitaire { get; set; }

        // المفتاح الأجنبي: لـ أشمن أمر شراء (Commande) تابع هاد السطر؟
        public int CommandeId { get; set; }
        public Commande? Commande { get; set; }

        // المفتاح الأجنبي: أشمن منتوج شرينا فهاد السطر؟
        public int ProduitId { get; set; }
        public Produit? Produit { get; set; }
    }
}