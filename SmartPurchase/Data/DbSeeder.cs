using Microsoft.AspNetCore.Identity;
using SmartPurchase.Models;

namespace SmartPurchase.Data
{
    // هاد الكلاس كتصاوب قاعدة البيانات أوتوماتيكياً وكتعمرها ببيانات تجربة (مرة وحدة فقط)
    public static class DbSeeder
    {
        public static void Seed(AppDbContext context)
        {
            // 1. كتكريي قاعدة البيانات SmartPurchaseDb وكاع الجداول إلا مازال ما كاينينش
            context.Database.EnsureCreated();

            // 2. إيلا ديجا كاينين أقسام فـ القاعدة، ما تعاودش تعمر من جديد
            if (context.Services.Any())
                return;

            // أداة رسمية من Microsoft لتشفير كلمات السر بأمان
            var hasher = new PasswordHasher<Utilisateur>();

            // 3. إضافة الأقسام
            var serviceInfo = new Service { Nom = "Informatique", BudgetAnnuel = 250000m };
            var serviceRh = new Service { Nom = "Ressources Humaines", BudgetAnnuel = 100000m };
            var serviceAchats = new Service { Nom = "Achats", BudgetAnnuel = 80000m };

            context.Services.AddRange(serviceInfo, serviceRh, serviceAchats);
            context.SaveChanges();

            // 4. إضافة 4 حسابات للتجربة (حساب لكل دور)
            var admin = new Administrateur
            {
                Nom = "Admin",
                Prenom = "Super",
                Email = "admin@smartpurchase.ma",
                Actif = true
            };
            admin.MotDePasseHash = hasher.HashPassword(admin, "Admin123!");

            var responsable = new Responsable
            {
                Nom = "Bennani",
                Prenom = "Sara",
                Email = "responsable@smartpurchase.ma",
                ServiceId = serviceInfo.Id,
                Actif = true
            };
            responsable.MotDePasseHash = hasher.HashPassword(responsable, "Resp123!");

            var employe = new Employe
            {
                Nom = "Alami",
                Prenom = "Ahmed",
                Email = "employe@smartpurchase.ma",
                Poste = "Développeur .NET",
                ServiceId = serviceInfo.Id,
                Actif = true
            };
            employe.MotDePasseHash = hasher.HashPassword(employe, "Emp123!");

            var agent = new AgentAchat
            {
                Nom = "Zaghi",
                Prenom = "Douaa",
                Email = "agent@smartpurchase.ma",
                ServiceId = serviceAchats.Id,
                Actif = true
            };
            agent.MotDePasseHash = hasher.HashPassword(agent, "Agent123!");

            context.Utilisateurs.AddRange(admin, responsable, employe, agent);
            context.SaveChanges();

            // 5. إضافة الفئات والمنتجات والمخزون ديالهم
            var catInfo = new Categorie { Libelle = "Matériel Informatique" };
            var catBureau = new Categorie { Libelle = "Fournitures de bureau" };
            context.Categories.AddRange(catInfo, catBureau);
            context.SaveChanges();

            var pcHp = new Produit
            {
                Reference = "IT-PC-001",
                Designation = "Ordinateur Portable HP ProBook",
                PrixEstimatif = 5000m,
                CategorieId = catInfo.Id,
                Stock = new Stock { QuantiteDisponible = 4, SeuilAlerte = 5 }
            };

            var imprimante = new Produit
            {
                Reference = "IT-IMP-002",
                Designation = "Imprimante Laser Canon",
                PrixEstimatif = 1800m,
                CategorieId = catInfo.Id,
                Stock = new Stock { QuantiteDisponible = 2, SeuilAlerte = 3 }
            };

            var papier = new Produit
            {
                Reference = "BUR-PAP-001",
                Designation = "Ramette Papier A4 (Carton)",
                PrixEstimatif = 250m,
                CategorieId = catBureau.Id,
                Stock = new Stock { QuantiteDisponible = 20, SeuilAlerte = 5 }
            };

            context.Produits.AddRange(pcHp, imprimante, papier);
            context.SaveChanges();

            // 6. إضافة الموردين وأثمنتهم
            var atlas = new Fournisseur
            {
                Nom = "Atlas Info SARL",
                Telephone = "0522-112233",
                Email = "contact@atlasinfo.ma",
                Adresse = "Casablanca"
            };
            var techMaroc = new Fournisseur
            {
                Nom = "TechMaroc Distribution",
                Telephone = "0537-445566",
                Email = "ventes@techmaroc.ma",
                Adresse = "Rabat"
            };
            context.Fournisseurs.AddRange(atlas, techMaroc);
            context.SaveChanges();

            context.TarifsFournisseurs.AddRange(
                new TarifFournisseur { FournisseurId = atlas.Id, ProduitId = pcHp.Id, PrixUnitaire = 4500m, DelaiLivraisonJours = 3 },
                new TarifFournisseur { FournisseurId = techMaroc.Id, ProduitId = pcHp.Id, PrixUnitaire = 4900m, DelaiLivraisonJours = 1 },
                new TarifFournisseur { FournisseurId = atlas.Id, ProduitId = imprimante.Id, PrixUnitaire = 1650m, DelaiLivraisonJours = 2 }
            );
            context.SaveChanges();
        }
    }
}