using SmartPurchase.Exceptions;

namespace SmartPurchase.Models
{
    // كيمثل المخزون المتوفر من كل منتوج فـ الشركة
    public class Stock
    {
        // المفتاح الأساسي (Primary Key)
        public int Id { get; set; }

        // الكمية الموجودة حالياً فـ المخزن
        public int QuantiteDisponible { get; set; }

        // الحد الأدنى للإنذار (إيلا وصل لـ 5 أو قل كيعطي تنبيه باش نشريو)
        public int SeuilAlerte { get; set; } = 5;

        // تاريخ وساعة آخر تحديث وقع على هاد المخزون
        public DateTime DateDerniereMaj { get; set; } = DateTime.Now;

        // علاقة 1..1 : لـ أشمن منتوج تابع هاد المخزون؟
        public int ProduitId { get; set; }
        public Produit? Produit { get; set; }

        // دالة كتزيد الكمية فـ الستوك ملي توصل السلعة، وكتحمي بـ Exception
        public void Ajouter(int quantite)
        {
            if (quantite <= 0)
                throw new QuantiteInvalideException("La quantité à ajouter au stock doit être positive.");

            QuantiteDisponible += quantite;
            DateDerniereMaj = DateTime.Now;
        }
    }
}