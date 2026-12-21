using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartPurchase.Models
{
    // الفئة الأم (مجردة abstract): كتجمع الصفات المشتركة لجميع مستخدمي النظام
    public abstract class Utilisateur
    {
        public int Id { get; set; }
        //Required:information obligatoire,StringLength(80):le nom ne depasse pas 80
        //string.Empty:la valeure initiale 0

        [Required, StringLength(80)]
        public string Nom { get; set; } = string.Empty;

        [Required, StringLength(80)]
        public string Prenom { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; } = string.Empty;

        // كلمة السر كتتخزن مشفرة (Hash) للأمان
        [Required]
        public string MotDePasseHash { get; set; } = string.Empty;

        // لتعطيل حساب موظف خرج من الشركة بلا ما نمسحو تاريخ الطلبات ديالو
        public bool Actif { get; set; } = true;

        // المفتاح الأجنبي: لأشمن قسم تابع المستخدم (؟ كتعني يقدر يكون فارغ للأدمين)
        public int? ServiceId { get; set; }
        public Service? Service { get; set; }

        //ne criee pas une colomne dans la base de donneés juste  retourner une valeure complet NOM+PRENOM
        [NotMapped]
        public abstract string Role { get; }

        // خاصية محسوبة غير للعرض (الاسم الكامل)
        [NotMapped]
        public string NomComplet => $"{Prenom} {Nom}";
    }

    // 1. الموظف العادي
    //entrer leure Fonction professionnelle (Comptable,Développeur,Technicien,Secrétaire)
    public class Employe : Utilisateur
    {
        [StringLength(100)]
        public string Poste { get; set; } = "Employé";

        public override string Role => "Employe";
    }

    // 2. المسؤول عن القسم
    public class Responsable : Utilisateur
    {
        public override string Role => "Responsable";
    }

    // 3. مسؤول المشتريات
    public class AgentAchat : Utilisateur
    {
        public override string Role => "AgentAchat";
    }

    // 4. مدير النظام
    public class Administrateur : Utilisateur
    {
        public override string Role => "Administrateur";
    }
}