using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartPurchase.Data;
using SmartPurchase.Models;

namespace SmartPurchase.Controllers
{
    [Authorize(Roles = "Administrateur")]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        // لوحة القيادة العامة للإدارة (للقراءة فقط - مطابقة للـ UML)
        public async Task<IActionResult> Index()
        {
            var statutsDemandes = await _context.DemandesAchat
                .AsNoTracking()
                .GroupBy(d => d.Statut)
                .Select(g => new { Statut = g.Key, Count = g.Count() })
                .ToListAsync();

            var counts = statutsDemandes.ToDictionary(x => x.Statut, x => x.Count);

            var depensesParService = await _context.Commandes
                .AsNoTracking()
                .Where(c => c.Statut != "Annulée" && c.DemandeAchat != null && c.DemandeAchat.Employe != null)
                .GroupBy(c => c.DemandeAchat!.Employe!.ServiceId)
                .Select(g => new { ServiceId = g.Key, Total = g.Sum(c => c.MontantTotal) })
                .ToListAsync();

            var services = await _context.Services
                .AsNoTracking()
                .OrderBy(s => s.Nom)
                .ToListAsync();

            var model = new DashboardViewModel
            {
                TotalUtilisateurs = await _context.Utilisateurs.CountAsync(),
                TotalServices = services.Count,
                TotalDemandes = counts.Values.Sum(),
                TotalDepense = await _context.Commandes
                    .Where(c => c.Statut != "Annulée")
                    .SumAsync(c => (decimal?)c.MontantTotal) ?? 0m,
                DemandesEnAttente = counts.GetValueOrDefault("En attente"),
                DemandesValidees = counts.GetValueOrDefault("Validée"),
                DemandesRefusees = counts.GetValueOrDefault("Refusée"),
                DemandesCommandees = counts.GetValueOrDefault("Commandée"),
                DemandesTerminees = counts.GetValueOrDefault("Terminée"),
                DateMiseAJour = DateTime.Now,
                BudgetsParService = services.Select(s => new ServiceBudgetItemViewModel
                {
                    ServiceNom = s.Nom,
                    BudgetAnnuel = s.BudgetAnnuel,
                    MontantDepense = depensesParService
                        .FirstOrDefault(d => d.ServiceId == s.Id)?.Total ?? 0m
                }).ToList()
            };

            return View(model);
        }
    }
}
