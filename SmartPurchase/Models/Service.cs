//DataAnnotations : للتحقق من صحة البيانات (Validation)
using System.ComponentModel.DataAnnotations;
//DataAnnotations.Schema : للتحكم فطريقة تخزين البيانات فـ Base de données
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartPurchase.Models
{
    // كيمثل الأقسام ديال الشركة (مثلاً: Informatique, RH, Comptabilité...)
    public class Service
    {
        // المفتاح الأساسي (Primary Key) فـ قاعدة البيانات — كيتزاد أوتوماتيكياً (1، 2، 3...)
        public int Id { get; set; }

        // اسم القسم: إجباري وما يفوتش 100 حرف
        [Required(ErrorMessage = "Le nom du service est obligatoire.")]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        // الميزانية السنوية ديال القسم (رقم عشري بـ 2 أرقام مورا الفاصلة)
        [Column(TypeName = "decimal(18,2)")]
        public decimal BudgetAnnuel { get; set; }

        // علاقة 1..* : كل قسم كيضم لائحة ديال المستخدمين (Collection)
        public ICollection<Utilisateur> Utilisateurs { get; set; } = new List<Utilisateur>();
    }
}