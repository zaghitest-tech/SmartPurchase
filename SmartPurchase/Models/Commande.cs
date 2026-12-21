using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartPurchase.Models
{
    // كيمثل أمر الشراء الرسمي (Bon de commande) اللي كيصيفطو Agent d'achat للمورد
    public class Commande
    {
        public int Id { get; set; }

        [Required, StringLength(30)]
        public string NumeroCommande { get; set; } = string.Empty;

        public DateTime DateCommande { get; set; } = DateTime.Now;

        [Required, StringLength(30)]
        public string Statut { get; set; } = "En cours";

        [Column(TypeName = "decimal(18,2)")]
        public decimal MontantTotal { get; set; }

        public int DemandeAchatId { get; set; }
        public DemandeAchat? DemandeAchat { get; set; }

        public int AgentAchatId { get; set; }
        public AgentAchat? AgentAchat { get; set; }

        public int FournisseurId { get; set; }
        public Fournisseur? Fournisseur { get; set; }

        public ICollection<LigneCommande> Lignes { get; set; } = new List<LigneCommande>();
        public ICollection<Reception> Receptions { get; set; } = new List<Reception>();

        public decimal CalculerTotal()
        {
            MontantTotal = Lignes.Sum(l => l.QuantiteCommandee * l.PrixUnitaire);
            return MontantTotal;
        }
    }
}