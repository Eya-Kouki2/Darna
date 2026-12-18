# Darna — Application de gestion et de location immobilière

Darna est une application web qui met en relation des **propriétaires** et des **locataires**.
Elle gère les annonces de logements, les réservations, les contrats, les paiements, la maintenance,
les avis, la messagerie et les notifications, avec un espace d'administration.

Projet réalisé dans le cadre du cours **.NET / ASP.NET Core MVC** — TEK-UP.

---

## Technologies

| Élément | Version |
|---|---|
| Framework | .NET 10.0 (SDK 10.0.401) |
| Type de projet | ASP.NET Core MVC |
| ORM | Entity Framework Core 10.0.0 |
| Base de données | SQL Server LocalDB |
| Authentification | ASP.NET Core Identity (rôles Admin, Owner, Tenant) |
| Interface | Bootstrap 5 + Bootstrap Icons |

---

## Prérequis

- [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server **LocalDB** (installé avec Visual Studio, ou avec SQL Server Express)
- Git
- Un éditeur : Visual Studio 2026 ou VS Code (avec l'extension **C# Dev Kit**)

Vérifier l'installation :

```bash
dotnet --version
git --version
```

---

## Installation et lancement

```bash
# 1. Récupérer le projet
git clone https://github.com/Eya-Kouki2/Darna.git
cd Darna

# 2. Restaurer les packages et l'outil Entity Framework
dotnet restore
dotnet tool restore

# 3. Lancer l'application
dotnet run
```

Ouvrir ensuite l'adresse affichée dans le terminal (par exemple `https://localhost:7xxx`).

> La base de données `DarnaDB` est **créée et mise à jour automatiquement** au démarrage
> (`Database.MigrateAsync()` dans `Program.cs`). Les rôles et un compte administrateur
> sont créés par `Data/DbSeeder.cs`.

### Compte administrateur (développement uniquement)

| Email | Mot de passe |
|---|---|
| `admin@darna.com` | `Admin123!` |

Les comptes **Propriétaire** et **Locataire** se créent depuis la page **Inscription**.

### Chaîne de connexion

Dans `appsettings.json` :

```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DarnaDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

---

## Rôles

| Rôle | Ce qu'il peut faire |
|---|---|
| **Admin** | Gérer les utilisateurs, valider ou rejeter les annonces, suspendre des comptes, traiter les signalements, modérer les avis, consulter les statistiques globales |
| **Owner** (propriétaire) | Publier et gérer ses logements, répondre aux réservations, échanger avec les locataires |
| **Tenant** (locataire) | Chercher un logement, réserver, payer, signaler un problème, donner un avis, échanger avec les propriétaires |

---

## Organisation de l'équipe

| Personne | Module | Branche Git |
|---|---|---|
| Personne 1 | Authentification & Administration | `feature/auth-admin` |
| Personne 2 | Logements & Recherche | `feature/properties-search` |
| Personne 3 | Réservations & Contrats | `feature/reservations-contracts` |
| Personne 4 | Paiements & Maintenance | `feature/payments-maintenance` |
| Personne 5 | Avis, Notifications & Dashboard | `feature/reviews-dashboard` |

---

## Structure du projet

```
Darna/
├── Areas/Admin/          → Espace administrateur (utilisateurs, annonces, signalements)
├── Controllers/          → Contrôleurs MVC (Account, Reviews, Messages, Notifications, Dashboard, Payments…)
├── Data/                 → ApplicationDbContext + DbSeeder (rôles et compte admin)
├── Migrations/           → Migrations Entity Framework (historique de la base)
├── Models/               → Entités (ApplicationUser, Property, Review, Message, Notification…)
├── Services/             → Logique métier réutilisable (UserService, NotificationService…)
├── ViewModels/           → Données préparées pour les vues (formulaires, dashboard)
├── Views/                → Pages Razor (.cshtml), un dossier par contrôleur
├── wwwroot/              → CSS, JavaScript, images, bibliothèques (Bootstrap)
├── Program.cs            → Configuration de l'application (services, Identity, routes)
└── appsettings.json      → Configuration (chaîne de connexion)
```

---

## Détail du module Personne 5 — Avis, Notifications & Dashboard

| Fonctionnalité | URL | Accès |
|---|---|---|
| Liste des logements avec note moyenne | `/Reviews` | Tout le monde |
| Avis d'un logement + formulaire | `/Reviews/Details/{id}` | Tout le monde (publier : Tenant) |
| Signaler un avis | bouton « Signaler » | Utilisateur connecté |
| Modération des avis signalés | `/Reviews/Moderation` | Admin |
| Messagerie | `/Messages` | Owner, Tenant |
| Notifications (cloche 🔔) | `/Notifications` | Utilisateur connecté |
| Tableau de bord selon le rôle | `/Dashboard` | Utilisateur connecté |

**Tables ajoutées :** `Reviews`, `Messages`, `Notifications`.

**Service réutilisable par toute l'équipe** — `INotificationService` :

```csharp
// Injecter le service dans un contrôleur
private readonly INotificationService _notif;

// Prévenir un utilisateur
await _notif.NotifyAsync(userId, "Votre réservation est acceptée", "/Reservations");

// Prévenir tous les utilisateurs d'un rôle
await _notif.NotifyRoleAsync("Admin", "Un nouveau logement attend une validation");
```

---

## Travailler avec Git

Règle commune : **personne ne développe directement sur `main`**.

```bash
# Se placer sur sa branche
git checkout feature/ma-branche

# Récupérer la dernière version
git pull

# Enregistrer son travail
git add .
git commit -m "Description claire du changement"
git push
```

Puis ouvrir une **Pull Request** sur GitHub vers `main`. Elle est fusionnée après vérification.

### Ajouter une migration après une modification des modèles

```bash
dotnet ef migrations add NomDeLaMigration
dotnet ef database update
```

---

## Points à coordonner avant l'intégration

- **Un seul modèle `Property`** : la version de la Personne 2 remplace la version temporaire.
  Elle doit garder `Id` et `Title`, et ajouter `OwnerId` (lien vers le propriétaire).
- **Un seul `ApplicationDbContext`**, basé sur `IdentityDbContext<ApplicationUser>`.
  Chaque module y ajoute ses `DbSet`.
- **Les utilisateurs** sont des `ApplicationUser` (Identity). Les autres modules utilisent
  leur `Id` plutôt que des tables séparées de locataires ou de propriétaires.
- Fusionner les branches **une par une** et tester l'application après chaque fusion.
