using System.ComponentModel.DataAnnotations;

namespace SmartPurchase.Models
{
    // كيمثل سطر واحد وسط طلب الشراء (منتوج واحد + الكمية المطلوبة منو)
    public class LigneDemande
    {
        public int Id { get; set; }

        // الكمية المطلوبة: خاصها تكون على الأقل 1 (ممنوع 0 أو سالب)
        [Range(1, int.MaxValue, ErrorMessage = "La quantité doit être au moins égale à 1.")]
        public int QuantiteDemandee { get; set; }

        // المفتاح الأجنبي: لـ أشمن طلب شراء تابع هاد السطر؟
        public int DemandeAchatId { get; set; }
        public DemandeAchat? DemandeAchat { get; set; }

        // المفتاح الأجنبي: أشمن منتوج مطلوب فهاد السطر؟
        public int ProduitId { get; set; }
        public Produit? Produit { get; set; }
    }
}