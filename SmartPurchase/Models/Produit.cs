using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartPurchase.Models
{
    // كيمثل أي منتوج أو مادة كتشريها الشركة (مثلاً: حاسوب HP، طابعة، أوراق A4...)
    public class Produit
    {
        public int Id { get; set; }

        // الكود المرجعي ديال المنتوج (مثلاً: "PC-HP-001")
        [Required(ErrorMessage = "La référence est obligatoire.")]
        [StringLength(50)]
        public string Reference { get; set; } = string.Empty;

        // اسم ووصف المنتوج (مثلاً: "Ordinateur Portable HP ProBook")
        [Required(ErrorMessage = "La désignation est obligatoire.")]
        [StringLength(150)]
        public string Designation { get; set; } = string.Empty;

        // الثمن التقديري التقريبي ديال المنتوج بالدرهم
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixEstimatif { get; set; }

        // المفتاح الأجنبي: لـ أشمن فئة تابع هاد المنتوج؟
        public int CategorieId { get; set; }
        public Categorie? Categorie { get; set; }

        // علاقة 1..1 مع المخزون ديال هاد المنتوج
        public Stock? Stock { get; set; }

        // لائحة الأثمنة اللي كيقترحوها مختلف الموردين لهاد المنتوج
        public ICollection<TarifFournisseur> TarifsFournisseurs { get; set; } = new List<TarifFournisseur>();
    }
}