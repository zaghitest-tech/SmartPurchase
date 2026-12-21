using System.ComponentModel.DataAnnotations;
using SmartPurchase.Exceptions;

namespace SmartPurchase.Models
{
    // كيمثل طلب الشراء اللي كيديرو الموظف (مثلاً: طلب 5 حواسيب لقسم المعلوميات)
    public class DemandeAchat
    {
        public int Id { get; set; }

        // الرقم المرجعي للطلب (مثلاً: "DA-2026-001")
        [Required, StringLength(30)]
        public string Reference { get; set; } = string.Empty;

        // تاريخ وساعة إرسال الطلب
        public DateTime DateDemande { get; set; } = DateTime.Now;

        // سبب الطلب (مثلاً: "Équipement des nouveaux employés")
        [Required(ErrorMessage = "Le motif de la demande est obligatoire.")]
        [StringLength(300)]
        public string Motif { get; set; } = string.Empty;

        // الأولوية: "Normale" أو "Urgente"
        [Required, StringLength(20)]
        public string Priorite { get; set; } = "Normale";

        // حالة الطلب: "En attente" -> "Validée" / "Refusée" -> "Commandée" -> "Terminée"
        [Required, StringLength(30)]
        public string Statut { get; set; } = "En attente";

        // سبب الرفض (كيتعمر فقط إيلا رفضو المسؤول)
        [StringLength(300)]
        public string? MotifRefus { get; set; }

        // شكون الموظف اللي صاوب الطلب؟ (إجباري)
        public int EmployeId { get; set; }
        public Employe? Employe { get; set; }

        // شكون المسؤول اللي وافق أو رفض؟ (فارغ فالبدية حتى يجاوب المسؤول)
        public int? ResponsableId { get; set; }
        public Responsable? Responsable { get; set; }

        // علاقة 1..* : الطلب فيه منتوج واحد أو بزاف د المنتجات (كل سطر فـ LigneDemande)
        public ICollection<LigneDemande> Lignes { get; set; } = new List<LigneDemande>();

        // دالة كتحسب التكلفة التقديرية الإجمالية للطلب
        public decimal CalculerMontantEstime()
        {
            return Lignes.Sum(l => l.QuantiteDemandee * (l.Produit?.PrixEstimatif ?? 0));
        }

        // دالة الموافقة على الطلب (كتحمي بـ Exception)
        public void Valider(int responsableId)
        {
            if (Statut != "En attente")
                throw new DemandeDejaTraiteeException();

            Statut = "Validée";
            ResponsableId = responsableId;
        }

        // دالة رفض الطلب (كتحمي بـ Exception)
        public void Refuser(int responsableId, string motifRefus)
        {
            if (Statut != "En attente")
                throw new DemandeDejaTraiteeException();

            Statut = "Refusée";
            ResponsableId = responsableId;
            MotifRefus = motifRefus;
        }
    }
}