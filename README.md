# SmartPurchase

Application web **ASP.NET Core 8 MVC** de gestion des achats et approvisionnements d'entreprise :

`Demande d'achat` &rarr; `Validation` &rarr; `Commande` &rarr; `Réception & Stock`

---

## Structure du dépôt

```text
SmartPurchase/
├── SmartPurchase.slnx          # Solution Visual Studio
├── global.json                 # Configuration du SDK .NET 8
├── docs/                       # Documentation et diagrammes UML
└── SmartPurchase/              # Projet Web ASP.NET Core MVC
    ├── Controllers/            # Contrôleurs MVC (Account, Home, Demandes)
    ├── Data/                   # AppDbContext (EF Core) et DbSeeder
    ├── Exceptions/             # Exceptions métier personnalisées
    ├── Models/                 # Entités et ViewModels
    ├── Views/                  # Vues Razor (.cshtml)
    ├── wwwroot/                # CSS, JS, images et bibliothèques front
    └── Program.cs              # Configuration DI, Auth Cookies et démarrage
```

---

## Technologies utilisées

* **Framework :** ASP.NET Core 8 MVC (`net8.0`)
* **ORM & Base de données :** Entity Framework Core `8.0.11` avec SQL Server LocalDB (`SmartPurchaseDb`)
* **Authentification & Sécurité :** Cookie Authentication, Claims par rôle et hachage `PasswordHasher<Utilisateur>`
* **Interface :** Razor Views, Bootstrap 5, CSS personnalisé & SVG

---

## Rôles et état d'avancement

| Rôle | Fonctionnalités | Statut |
| :--- | :--- | :---: |
| **Authentification** | Connexion sécurisée, déconnexion, redirection par rôle (`AccessDenied`) | Terminé |
| **Employé** | Accueil, création de demande multi-lignes, suivi (`Mes demandes`, stepper 4 étapes, `Détails`) | Terminé |
| **Responsable** | Validation / refus des demandes du service avec motif obligatoire | À venir |
| **Agent d'achat** | Gestion fournisseurs/tarifs, bons de commande, réceptions et mise à jour du stock | À venir |
| **Administrateur** | Gestion des utilisateurs, services, catalogue produits et tableau de bord global | À venir |

> Pour le détail complet de toutes les tâches restantes (contrôleurs, vues, règles métier et tests), consultez [docs/ROADMAP.md](docs/ROADMAP.md).

---

## Comptes de test (`DbSeeder`)

Au premier lancement de l'application, `DbSeeder` crée automatiquement la base de données `SmartPurchaseDb` et insère les comptes suivants :

| Rôle | Email | Mot de passe |
| :--- | :--- | :--- |
| **Employé** | `employe@smartpurchase.ma` | `Emp123!` |
| **Responsable** | `responsable@smartpurchase.ma` | `Resp123!` |
| **Agent d'achat** | `agent@smartpurchase.ma` | `Agent123!` |
| **Administrateur** | `admin@smartpurchase.ma` | `Admin123!` |

---

## Lancer le projet en local

1. Cloner le dépôt :
   ```powershell
   git clone https://github.com/zaghitest-tech/SmartPurchase.git
   ```
2. Ouvrir `SmartPurchase.slnx` dans **Visual Studio**.
3. Lancer l'application avec **`F5`** (profil `https`). La base de données `SmartPurchaseDb` sera créée et initialisée automatiquement sur `(localdb)\MSSQLLocalDB`.

> **Remarque SDK :** Si Visual Studio signale que la version `8.0.428` définie dans `global.json` n'est pas installée, remplacez `"8.0.428"` par `"8.0.100"` (en conservant `"rollForward": "latestFeature"`).
