using System.ComponentModel.DataAnnotations;

namespace SmartPurchase.Models
{
    // ViewModel خاص بإنشاء وتعديل حسابات المستخدمين من طرف الآدمين
    public class UtilisateurFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(80)]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        [StringLength(80)]
        public string Prenom { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'email est obligatoire.")]
        [EmailAddress(ErrorMessage = "Format d'email invalide.")]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        // إجبارية عند الإنشاء، واختيارية عند التعديل (إلا بغى الآدمين يبدلها)
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Le mot de passe doit contenir au moins 6 caractères.")]
        public string? MotDePasse { get; set; }

        [Required(ErrorMessage = "Le rôle est obligatoire.")]
        public string Role { get; set; } = "Employe";

        // إجباري لـ Employe و Responsable، واختياري لـ AgentAchat و Administrateur
        public int? ServiceId { get; set; }

        // كيتستعمل إلا كان الدور هو Employe
        [StringLength(100)]
        public string? Poste { get; set; }

        public bool Actif { get; set; } = true;
    }
}