namespace SmartPurchase.Models
{
    public class DashboardViewModel
    {
        public int TotalUtilisateurs { get; set; }
        public int TotalServices { get; set; }
        public int TotalDemandes { get; set; }
        public decimal TotalDepense { get; set; }

        public int DemandesEnAttente { get; set; }
        public int DemandesValidees { get; set; }
        public int DemandesRefusees { get; set; }
        public int DemandesCommandees { get; set; }
        public int DemandesTerminees { get; set; }

        public DateTime DateMiseAJour { get; set; } = DateTime.Now;

        public List<ServiceBudgetItemViewModel> BudgetsParService { get; set; } = new();
    }

    public class ServiceBudgetItemViewModel
    {
        public string ServiceNom { get; set; } = string.Empty;
        public decimal BudgetAnnuel { get; set; }
        public decimal MontantDepense { get; set; }

        public decimal PourcentageConsommation =>
            BudgetAnnuel > 0
                ? Math.Round((MontantDepense / BudgetAnnuel) * 100m, 1)
                : 0m;
    }
}
