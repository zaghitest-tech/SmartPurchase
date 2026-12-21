using System.ComponentModel.DataAnnotations;

namespace SmartPurchase.Models
{
    // كيمثل الشركات الموردة اللي كتشري منهم الشركة ديالنا السلعة
    public class Fournisseur
    {
        // المفتاح الأساسي (Primary Key)
        public int Id { get; set; }

        // اسم الشركة الموردة: إجباري وما يفوتش 120 حرف
        [Required(ErrorMessage = "Le nom du fournisseur est obligatoire.")]
        [StringLength(120)]
        public string Nom { get; set; } = string.Empty;

        // رقم الهاتف ديال المورد
        [StringLength(30)]
        public string Telephone { get; set; } = string.Empty;

        // البريد الإلكتروني: خاصو يكون بصيغة إيميل صحيحة (فيه @)
        [EmailAddress(ErrorMessage = "Format d'email invalide.")]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        // عنوان الشركة الموردة
        [StringLength(250)]
        public string Adresse { get; set; } = string.Empty;

        // علاقة 1..* : لائحة العروض والأثمنة اللي كيقترحها هاد المورد
        public ICollection<TarifFournisseur> Tarifs { get; set; } = new List<TarifFournisseur>();
    }
}