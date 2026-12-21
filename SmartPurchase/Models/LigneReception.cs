using System.ComponentModel.DataAnnotations;

namespace SmartPurchase.Models
{
    // كيمثل سطر واحد وسط وصل الاستلام (المنتوج + الكمية اللي وصلات فعلياً للشركة)
    public class LigneReception
    {
        public int Id { get; set; }

        // الكمية اللي وصلات فعلياً فهاد الاستلام (خاصها تكون على الأقل 1)
        [Range(1, int.MaxValue, ErrorMessage = "La quantité reçue doit être au moins 1.")]
        public int QuantiteRecue { get; set; }

        // المفتاح الأجنبي: لـ أشمن وصل استلام (Reception) تابع هاد السطر؟
        public int ReceptionId { get; set; }
        public Reception? Reception { get; set; }

        // المفتاح الأجنبي: أشمن منتوج وصل؟
        public int ProduitId { get; set; }
        public Produit? Produit { get; set; }
    }
}