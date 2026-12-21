using Microsoft.EntityFrameworkCore;
using SmartPurchase.Models;

namespace SmartPurchase.Data
{
    // القنطرة بين كلاسات C# وجداول قاعدة البيانات SQL Server
    public class AppDbContext : DbContext
    {
        // On transmet les paramètres de configuration au constructeur de la classe parente
        // DbContext afin de configurer la connexion à la base de données.
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // كل DbSet كيمثل جدول فـ قاعدة البيانات
        public DbSet<Service> Services { get; set; }
        public DbSet<Utilisateur> Utilisateurs { get; set; }
        public DbSet<Employe> Employes { get; set; }
        public DbSet<Responsable> Responsables { get; set; }
        public DbSet<AgentAchat> AgentsAchat { get; set; }
        public DbSet<Administrateur> Administrateurs { get; set; }

        public DbSet<Categorie> Categories { get; set; }
        public DbSet<Produit> Produits { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Fournisseur> Fournisseurs { get; set; }
        public DbSet<TarifFournisseur> TarifsFournisseurs { get; set; }

        public DbSet<DemandeAchat> DemandesAchat { get; set; }
        public DbSet<LigneDemande> LignesDemande { get; set; }
        public DbSet<Commande> Commandes { get; set; }
        public DbSet<LigneCommande> LignesCommande { get; set; }
        public DbSet<Reception> Receptions { get; set; }
        public DbSet<LigneReception> LignesReception { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. إعداد الوراثة (TPH): جدول واحد Utilisateurs وفيه عمود RoleType كيفرق بين 4 أدوار
            modelBuilder.Entity<Utilisateur>()
                .HasDiscriminator<string>("RoleType")
                .HasValue<Employe>("Employe")
                .HasValue<Responsable>("Responsable")
                .HasValue<AgentAchat>("AgentAchat")
                .HasValue<Administrateur>("Administrateur");

            // 2. منع تكرار الإيميل وأرقام المراجع فـ قاعدة البيانات
            modelBuilder.Entity<Utilisateur>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<Produit>().HasIndex(p => p.Reference).IsUnique();
            modelBuilder.Entity<DemandeAchat>().HasIndex(d => d.Reference).IsUnique();
            modelBuilder.Entity<Commande>().HasIndex(c => c.NumeroCommande).IsUnique();
            modelBuilder.Entity<Reception>().HasIndex(r => r.NumeroReception).IsUnique();

            // 3. علاقة 1..1 بين Produit و Stock
            modelBuilder.Entity<Produit>()
                .HasOne(p => p.Stock)
                .WithOne(s => s.Produit)
                .HasForeignKey<Stock>(s => s.ProduitId)
                .OnDelete(DeleteBehavior.Cascade);

            // 4. علاقة 1 -> 0..1 : طلب شراء واحد يقدر يولّد أمر شراء واحد فقط
            modelBuilder.Entity<Commande>()
                .HasOne(c => c.DemandeAchat)
                .WithOne()
                .HasForeignKey<Commande>(c => c.DemandeAchatId)
                .OnDelete(DeleteBehavior.Restrict);

            // 5. حماية العلاقات فـ SQL Server من المسح العشوائي وأخطاء Cascade
            modelBuilder.Entity<Utilisateur>()
                .HasOne(u => u.Service)
                .WithMany(s => s.Utilisateurs)
                .HasForeignKey(u => u.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DemandeAchat>()
                .HasOne(d => d.Employe)
                .WithMany()
                .HasForeignKey(d => d.EmployeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DemandeAchat>()
                .HasOne(d => d.Responsable)
                .WithMany()
                .HasForeignKey(d => d.ResponsableId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Commande>()
                .HasOne(c => c.AgentAchat)
                .WithMany()
                .HasForeignKey(c => c.AgentAchatId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Commande>()
                .HasOne(c => c.Fournisseur)
                .WithMany()
                .HasForeignKey(c => c.FournisseurId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reception>()
                .HasOne(r => r.Commande)
                .WithMany(c => c.Receptions)
                .HasForeignKey(r => r.CommandeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reception>()
                .HasOne(r => r.AgentAchat)
                .WithMany()
                .HasForeignKey(r => r.AgentAchatId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LigneDemande>()
                .HasOne(l => l.Produit)
                .WithMany()
                .HasForeignKey(l => l.ProduitId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LigneCommande>()
                .HasOne(l => l.Produit)
                .WithMany()
                .HasForeignKey(l => l.ProduitId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LigneReception>()
                .HasOne(l => l.Produit)
                .WithMany()
                .HasForeignKey(l => l.ProduitId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TarifFournisseur>()
                .HasOne(t => t.Produit)
                .WithMany(p => p.TarifsFournisseurs)
                .HasForeignKey(t => t.ProduitId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}