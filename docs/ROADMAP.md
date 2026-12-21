# Feuille de route détaillée — SmartPurchase

Ce document recense l'avancement du projet **SmartPurchase** et le détail des fonctionnalités restantes à développer en équipe.

---

## Déjà réalisé (Terminé)

- [x] **Modélisation & Base de données (`Models/`, `Data/`, `Exceptions/`)**
  - Héritage TPH `Utilisateur` (`Employe`, `Responsable`, `AgentAchat`, `Administrateur`)
  - Entités métier : `Service`, `Categorie`, `Produit`, `Stock`, `Fournisseur`, `TarifFournisseur`, `DemandeAchat`, `LigneDemande`, `Commande`, `LigneCommande`, `Reception`, `LigneReception`
  - Contraintes `AppDbContext` (`IsUnique()`, `DeleteBehavior.Restrict`) et initialisation `DbSeeder`
  - Exceptions métier : `QuantiteInvalideException`, `DemandeDejaTraiteeException`, `ReceptionDepasseCommandeException`
- [x] **Authentification & Sécurité (`AccountController`, `Views/Account/`)**
  - Connexion par Cookie Authentication & Claims (`Role`, `ServiceId`)
  - Hachage sécurisé via `PasswordHasher<Utilisateur>`
  - Pages `Login` et `AccessDenied`
- [x] **Espace Employé (`HomeController`, `DemandesController`, `Views/Demandes/`)**
  - `Home/Index` : accueil personnalisé + demandes récentes + accès rapide
  - `Demandes/MesDemandes` : liste des demandes de l'employé connecté + suivi stepper 4 étapes (`_DemandeStepper`)
  - `Demandes/Create` : formulaire multi-lignes dynamique avec calcul estimatif en temps réel (`DH`)
  - `Demandes/Details` : fiche détaillée d'une demande (protégée contre l'accès aux demandes d'autres employés)
- [x] **Identité visuelle (`wwwroot/css/site.css`, `Views/Shared/_Layout.cshtml`)**
  - Charte bordeaux (`#6B0F1A` / `#3A0911`), crème (`#FAF7F2`) et or (`#D4A24C`), responsive

---

## Travail restant à faire (À venir)

### 1. Espace Responsable — Validation des demandes
- [ ] **Contrôleur** : ajouter les actions dédiées (`[Authorize(Roles = "Responsable")]`) dans `DemandesController` (ou `ValidationController`)
  - [ ] Lister uniquement les demandes des employés appartenant au même `ServiceId` que le responsable connecté
  - [ ] Filtrer / mettre en avant les demandes au statut `"En attente"`
  - [ ] Action `Valider(int id)` appelant `demande.Valider(responsableId)` (protégée par `DemandeDejaTraiteeException`)
  - [ ] Action `Refuser(int id, string motifRefus)` rendant `MotifRefus` obligatoire et appelant `demande.Refuser(responsableId, motifRefus)`
  - [ ] Vérifier / afficher la comparaison entre le montant estimé de la demande et le `BudgetAnnuel` du `Service`
- [ ] **Vues & Navigation**
  - [ ] Lien `Demandes à valider` dans `_Layout.cshtml` pour le rôle `Responsable`
  - [ ] Vue de la liste des demandes du service + boutons d'action (Valider / Refuser avec modal pour `MotifRefus`)
  - [ ] Mettre à jour la carte `Responsable` dans `Home/Index.cshtml` avec un lien direct fonctionnel

---

### 2. Espace Agent d'achat — Fournisseurs, Tarifs & Commandes
- [ ] **Fournisseurs & Tarifs (`FournisseursController`)** — `[Authorize(Roles = "AgentAchat")]`
  - [ ] CRUD des `Fournisseur` (`Nom`, `Telephone`, `Email`, `Adresse`)
  - [ ] Gestion des `TarifFournisseur` par produit (`PrixUnitaire`, `DelaiLivraisonJours`) pour comparer les offres fournisseurs
- [ ] **Commandes (`CommandesController`)** — `[Authorize(Roles = "AgentAchat")]`
  - [ ] Lister les demandes au statut `"Validée"` prêtes à être commandées
  - [ ] Créer une `Commande` à partir d'une `DemandeAchat` (`DemandeAchatId`, choix du `FournisseurId`, génération de `NumeroCommande`, `LigneCommande` avec `CalculerTotal()`)
  - [ ] Passer automatiquement le statut de la `DemandeAchat` associée à `"Commandée"`
  - [ ] Consulter la liste et le détail (bon de commande imprimable / PDF) de chaque `Commande`
- [ ] **Vues & Navigation**
  - [ ] Liens `Fournisseurs` et `Commandes` dans `_Layout.cshtml` pour `AgentAchat`
  - [ ] Mettre à jour les cartes `AgentAchat` dans `Home/Index.cshtml`

---

### 3. Espace Agent d'achat — Réceptions & Stock
- [ ] **Réceptions (`ReceptionsController`)** — `[Authorize(Roles = "AgentAchat")]`
  - [ ] Lister les commandes `"En cours"` en attente de livraison
  - [ ] Enregistrer une `Reception` (`NumeroReception`, `DateReception`, `Observation`, `LigneReception`)
  - [ ] Vérifier que la quantité reçue cumulée ne dépasse pas `QuantiteCommandee` (`ReceptionDepasseCommandeException`)
  - [ ] Mettre à jour automatiquement `Stock.Ajouter(quantiteRecue)` pour chaque produit reçu
  - [ ] Mettre à jour le statut de la `Commande` et passer la `DemandeAchat` à `"Terminée"` une fois entièrement livrée
- [ ] **Suivi du Stock (`StockController` ou vue dédiée)**
  - [ ] Afficher la liste des `Stock` (`QuantiteDisponible`, `SeuilAlerte`, `DateDerniereMaj`)
  - [ ] Mettre en évidence les produits en alerte (`QuantiteDisponible <= SeuilAlerte`)
  - [ ] Mettre à jour la carte `Réceptions & Stock` dans `Home/Index.cshtml` et ajouter le lien dans `_Layout.cshtml`

---

### 4. Espace Administrateur — Administration & Dashboard
- [ ] **Gestion des Utilisateurs (`UtilisateursController`)** — `[Authorize(Roles = "Administrateur")]`
  - [ ] Lister, créer, modifier et activer/désactiver (`Actif`) les comptes (`Employe`, `Responsable`, `AgentAchat`, `Administrateur`) avec hachage `PasswordHasher`
- [ ] **Gestion des Services (`ServicesController`)** — `[Authorize(Roles = "Administrateur")]`
  - [ ] CRUD des `Service` (`Nom`, `BudgetAnnuel`)
- [ ] **Gestion du Catalogue (`ProduitsController`)** — `[Authorize(Roles = "Administrateur")]`
  - [ ] CRUD des `Categorie` et `Produit` (`Reference`, `Designation`, `PrixEstimatif`, initialisation du `Stock`)
- [ ] **Dashboard Analytics (`DashboardController`)** — `[Authorize(Roles = "Administrateur")]`
  - [ ] Vue globale en lecture seule : nombre d'utilisateurs, services, demandes, total dépensé (`Commandes` en `DH`)
  - [ ] Répartition des demandes par statut + suivi `BudgetAnnuel` vs montant dépensé par `Service`
  - [ ] Export / impression PDF (`window.print()`)
  - [ ] Liens dans `_Layout.cshtml` et sur les cartes `Administrateur` de `Home/Index.cshtml`

---

### 5. Qualité, Tests & Finalisation
- [ ] **Tests unitaires (`xUnit`)**
  - [ ] Tests sur `DemandeAchat.Valider()`, `DemandeAchat.Refuser()`, `DemandeDejaTraiteeException`
  - [ ] Tests sur `Commande.CalculerTotal()` et `Stock.Ajouter()` (`QuantiteInvalideException`)
  - [ ] Tests de vérification des quantités de réception (`ReceptionDepasseCommandeException`)
- [ ] **Tests manuels de bout en bout (Bout en bout)**
  - [ ] Scénario complet : `Employé` crée demande &rarr; `Responsable` valide &rarr; `AgentAchat` commande &rarr; `AgentAchat` réceptionne &rarr; `Stock` mis à jour &rarr; `Administrateur` vérifie le Dashboard
- [ ] **Documentation (`docs/`)**
  - [ ] Ajouter les captures des diagrammes UML (cas d'utilisation, classes, séquence) dans `docs/`
