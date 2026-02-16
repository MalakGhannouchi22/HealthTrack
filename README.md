# 📁 STRUCTURE DU PROJET HEALTHTRACK
## 📋 TABLE DES MATIÈRES

1. [Vue d'ensemble](#vue-densemble)
2. [Structure des dossiers](#structure-des-dossiers)
3. [Contrôleurs](#contrôleurs)
4. [Modèles](#modèles)
5. [Services](#services)
6. [Vues](#vues)
7. [Design System](#design-system)
8. [Configuration](#configuration)
9. [Base de données](#base-de-données)

---

## 🎯 VUE D'ENSEMBLE

HealthTrack est une application web ASP.NET Core MVC pour la gestion de rendez-vous médicaux. Le projet suit une architecture MVC classique avec une séparation claire des responsabilités.

### Technologies utilisées

- **Framework :** ASP.NET Core MVC 8.0
- **ORM :** Entity Framework Core 8.0
- **Base de données :** SQL Server (LocalDB)
- **Frontend :** Bootstrap 5, Font Awesome 6, jQuery, DataTables
- **PDF :** QuestPDF
- **Design System :** CSS Custom Properties (Variables CSS)

---

## 📂 STRUCTURE DES DOSSIERS

```
HealthTrack/
├── Controllers/          # Contrôleurs MVC (6 fichiers)
├── Models/              # Modèles de données (5 fichiers)
├── Views/               # Vues Razor (18 fichiers)
├── Services/            # Services métier (8 fichiers)
├── Data/                # Contexte EF Core (1 fichier)
├── Helpers/             # Classes utilitaires (1 fichier)
├── Migrations/          # Migrations EF Core (7 fichiers)
├── Properties/          # Configuration (1 fichier)
├── wwwroot/             # Fichiers statiques
│   ├── css/            # Feuilles de style
│   ├── js/             # Scripts JavaScript
│   └── uploads/        # Fichiers uploadés
├── Program.cs           # Point d'entrée de l'application
├── appsettings.json     # Configuration principale
└── HealthTrack.csproj   # Fichier projet
```

---

## 🎮 CONTRÔLEURS (6 fichiers)

**Description :** Contrôleurs MVC qui gèrent les requêtes HTTP et la logique de présentation.

### 1. **AccountController.cs**
- **Rôle :** Gestion de l'authentification et des comptes utilisateurs
- **Actions principales :**
  - `Login()` - Connexion des utilisateurs
  - `SignUp()` - Inscription (Patient, Médecin, Admin) avec validation inline des fichiers
  - `Logout()` - Déconnexion
  - `Profile()` - Affichage du profil utilisateur
  - `UpdateProfile()` - Mise à jour du profil utilisateur
- **Dépendances :** IUserService, IMedecinService, ApplicationDbContext, IWebHostEnvironment
- **Note :** Validation des fichiers uploadés effectuée directement dans le contrôleur

### 2. **AdminController.cs**
- **Rôle :** Interface d'administration
- **Actions principales :**
  - `Index()` - Tableau de bord admin (statistiques, médecins en attente, médecins validés)
  - `ValiderMedecin()` - Validation/rejet des médecins
  - `SupprimerMedecin()` - Suppression d'un médecin et de son compte utilisateur
  - `ListeUsers()` - Affiche la liste de tous les utilisateurs avec leurs rôles
  - `SupprimerUser()` - Supprime un utilisateur et toutes ses données associées
- **Sécurité :** Vérification de session simple (rôle "Admin")
- **Dépendances :** IMedecinService, IUserService, IRendezVousService, ApplicationDbContext

### 3. **HomeController.cs**
- **Rôle :** Page d'accueil publique
- **Actions principales :**
  - `Index()` - Affiche les médecins validés (6 premiers)
  - `Error()` - Gestion des erreurs
- **Dépendances :** IMedecinService

### 4. **MedecinsController.cs**
- **Rôle :** Interface médecin
- **Actions principales :**
  - `Dashboard()` - Tableau de bord médecin (rendez-vous à venir/passés, dossiers récents)
  - `CreerDossier()` - Création d'un nouveau dossier patient (génère PDF, marque RV "Terminé")
  - `TelechargerPdf()` - Téléchargement du PDF d'un dossier patient
  - `Visites()` - Liste de tous les dossiers patients créés par le médecin
- **Sécurité :** Vérification de session simple (rôle "Medecin")
- **Dépendances :** IRendezVousService, IMedecinService, ApplicationDbContext, IPdfService
- **Note :** Génération automatique du numéro de dossier (format A001, A002, etc.)

### 5. **PatientsController.cs**
- **Rôle :** Interface patient
- **Actions principales :**
  - `Dashboard()` - Tableau de bord patient (rendez-vous planifiés/passés)
  - `AnnulerRendezVous()` - Annulation d'un rendez-vous
  - `Rapports()` - Affiche la liste de tous les rapports médicaux du patient
  - `TelechargerRapport()` - Téléchargement d'un rapport médical PDF par le patient
- **Sécurité :** Vérification de session simple (rôle "Patient")
- **Dépendances :** IRendezVousService, IMedecinService, ApplicationDbContext, IPdfService

### 6. **RendezVousController.cs**
- **Rôle :** Gestion des rendez-vous
- **Actions principales :**
  - `Create()` - Création d'un nouveau rendez-vous (avec transactions atomiques pour éviter les doubles réservations)
  - `ListeMedecins()` - Liste des médecins disponibles
  - `GetAvailableSlots()` - API pour récupérer les créneaux disponibles d'un médecin pour un mois donné
- **Dépendances :** IRendezVousService, IMedecinService, ApplicationDbContext

---

## 📊 MODÈLES (5 fichiers)

**Description :** Modèles de données Entity Framework Core.

### 1. **User.cs**
- **Rôle :** Modèle utilisateur de base
- **Propriétés principales :**
  - `UserID` (int, PK)
  - `Email` (string, unique, required)
  - `MotDePasse` (string, required)
  - `Nom`, `Prenom` (string, required)
  - `Num_Tel` (string, nullable)
  - `Role` (string, required) - "Admin", "Medecin", "Patient"
- **Relations :**
  - One-to-One avec `Medecin`
  - One-to-One avec `Patient`

### 2. **Medecin.cs**
- **Rôle :** Modèle médecin
- **Propriétés principales :**
  - `MedecinID` (int, PK)
  - `UserID` (int, FK vers User)
  - `Specialite` (string, required)
  - `CIN` (string, unique, required)
  - `Attestation` (string, nullable) - Chemin vers le fichier
  - `Valide` (bool) - Statut de validation par l'admin
  - `Latitude`, `Longitude` (decimal?, nullable) - Coordonnées GPS
- **Relations :**
  - One-to-One avec `User`
  - One-to-Many avec `RendezVous`

### 3. **Patient.cs**
- **Rôle :** Modèle patient
- **Propriétés principales :**
  - `PatientID` (int, PK)
  - `UserID` (int, FK vers User)
- **Relations :**
  - One-to-One avec `User`
  - One-to-Many avec `RendezVous`

### 4. **RendezVous.cs**
- **Rôle :** Modèle rendez-vous
- **Propriétés principales :**
  - `RendezVousID` (int, PK)
  - `DateRendezVous` (DateTime, required)
  - `MedecinID` (int, FK vers Medecin)
  - `PatientID` (int, FK vers Patient)
  - `Statut` (string, required) - "En attente", "Confirmé", "Annulé", "Terminé"
- **Relations :**
  - Many-to-One avec `Medecin`
  - Many-to-One avec `Patient`

### 5. **DossierPatient.cs**
- **Rôle :** Modèle dossier médical patient
- **Propriétés principales :**
  - `DossierID` (int, PK)
  - `RendezVousID` (int, FK vers RendezVous)
  - `MedecinID` (int, FK vers Medecin)
  - `PatientID` (int, FK vers Patient)
  - `NomComplet` (string, required)
  - `NumeroDossier` (string, nullable) - Format A001, A002, etc.
  - `Age`, `Sexe` (int, string, required)
  - `DateConsultation` (DateTime, required)
  - `Taille`, `Poids`, `IMC` (decimal, required/nullable)
  - `TensionArterielle`, `FrequenceCardiaque`, `Temperature` (string, int, decimal)
  - `HbA1c`, `Cholesterol` (decimal?, nullable)
  - `Allergies`, `Diagnostic`, `Traitement`, `Notes` (string, required/nullable)
  - `DateAjout` (DateTime) - Généré automatiquement avec UtcNow
- **Relations :**
  - Many-to-One avec `RendezVous`
  - Many-to-One avec `Medecin`
  - Many-to-One avec `Patient`

---

## 🔧 SERVICES (8 fichiers)

**Description :** Services métier pour la logique applicative.

### Interfaces

#### 1. **IUserService.cs**
- `AuthenticateAsync(string email, string password)` - Authentification
- `CreateUserAsync(User user)` - Création d'utilisateur
- `UserExistsAsync(string email)` - Vérification d'existence

#### 2. **IMedecinService.cs**
- `CreateMedecinAsync(Medecin medecin)` - Création de médecin
- `GetMedecinsEnAttenteAsync()` - Médecins en attente de validation
- `GetMedecinByIdAsync(int id)` - Récupération par ID
- `UpdateMedecinValidationAsync(int medecinId, bool valide)` - Mise à jour validation
- `GetMedecinsValidesAsync()` - Médecins validés

#### 3. **IRendezVousService.cs**
- `CreateRendezVousAsync(RendezVous rendezVous)` - Création de rendez-vous
- `GetRendezVousByMedecinAsync(int medecinId)` - Rendez-vous d'un médecin
- `GetRendezVousByPatientAsync(int patientId)` - Rendez-vous d'un patient
- `GetRendezVousByIdAsync(int id)` - Récupération par ID
- `UpdateRendezVousStatutAsync(int rendezVousId, string statut)` - Mise à jour statut

#### 4. **IPdfService.cs**
- `GenerateDossierPatientPdf(DossierPatient dossier, Medecin medecin, Patient patient, User medecinUser, User patientUser)` - Génération PDF

### Implémentations

#### 1. **UserService.cs**
- Implémentation de `IUserService`
- Authentification simple (mot de passe en clair)
- Validation des paramètres null

#### 2. **MedecinService.cs**
- Implémentation de `IMedecinService`
- Gestion de la validation des médecins
- Validation des paramètres null

#### 3. **RendezVousService.cs**
- Implémentation de `IRendezVousService`
- Validation des statuts avec `RendezVousStatusValidator`
- Validation des paramètres null

#### 4. **PdfService.cs**
- Implémentation de `IPdfService`
- Utilise QuestPDF pour générer les PDFs
- Format professionnel avec en-tête, informations patient/médecin, détails médicaux
- Nom de fichier : `NomPatient_DateConsultation.pdf`

---

## 🎨 VUES (18 fichiers)

**Description :** Vues Razor pour l'interface utilisateur.

### Layouts et Partials

#### 1. **_Layout.cshtml**
- Layout principal de l'application
- Navbar responsive avec support thème sombre
- Footer avec informations de contact
- **Note :** Tous les styles navbar ont été extraits vers `design-system.css` (refactoring récent)

#### 2. **_ViewStart.cshtml**
- Définit le layout par défaut

#### 3. **_ViewImports.cshtml**
- Imports globaux pour les vues

#### 4. **Shared/Error.cshtml**
- Page d'erreur générique

### Account (3 fichiers)

#### 1. **Login.cshtml**
- Formulaire de connexion
- **Améliorations récentes :** Styles inline remplacés par classes utilitaires, attributs ARIA ajoutés

#### 2. **SignUp.cshtml**
- Formulaire d'inscription (Patient, Médecin, Admin)
- Upload de fichiers (attestation pour médecins)

#### 3. **Profile.cshtml**
- Affichage et modification du profil
- Carte interactive (Leaflet) pour les médecins (sélection de localisation)

### Home (2 fichiers)

#### 1. **Index.cshtml**
- Page d'accueil publique
- Hero section avec gradient
- Section "À propos"
- Liste des médecins (6 premiers)
- Section contact
- **Améliorations récentes :** Tous les styles inline remplacés par classes utilitaires, attributs ARIA ajoutés

#### 2. **Error.cshtml**
- Page d'erreur personnalisée

### Admin (2 fichiers)

#### 1. **Index.cshtml**
- Tableau de bord administrateur
- Statistiques (cartes avec gradients)
- Liste des médecins en attente de validation
- Liste des médecins validés
- **Améliorations récentes :** Gradients inline remplacés par classes utilitaires

#### 2. **ListeUsers.cshtml**
- Liste de tous les utilisateurs
- Tableau avec DataTables

### Medecins (3 fichiers)

#### 1. **Dashboard.cshtml**
- Tableau de bord médecin
- Informations du profil
- Statistiques (rendez-vous à venir, terminés, annulés)
- Liste des rendez-vous à venir
- Liste des dossiers récents
- Historique des rendez-vous
- **Améliorations récentes :** Styles inline remplacés par classes utilitaires, utilisation de `.stat-card`

#### 2. **CreerDossier.cshtml**
- Formulaire de création de dossier patient
- Champs médicaux complets
- Numéro de dossier automatique (readonly)
- **Note :** Utilise le design system avec variables CSS

#### 3. **Visites.cshtml**
- Liste de tous les dossiers patients créés par le médecin
- Tableau avec DataTables
- Lien de téléchargement PDF pour chaque dossier

### Patients (2 fichiers)

#### 1. **Dashboard.cshtml**
- Tableau de bord patient
- Actions rapides (profil, rapports, prendre rendez-vous)
- Liste des rendez-vous planifiés
- Historique des rendez-vous
- **Améliorations récentes :** Styles inline remplacés par classes utilitaires

#### 2. **Rapports.cshtml**
- Liste de tous les rapports médicaux du patient
- Tableau avec DataTables
- Lien de téléchargement PDF pour chaque rapport

### RendezVous (2 fichiers)

#### 1. **Create.cshtml**
- Formulaire de prise de rendez-vous
- Sélection du médecin
- Calendrier interactif avec créneaux disponibles
- Validation côté client et serveur

#### 2. **ListeMedecins.cshtml**
- Liste de tous les médecins disponibles
- Filtres par spécialité
- Lien vers la prise de rendez-vous

---

## 🎨 DESIGN SYSTEM

**Description :** Système de design centralisé pour la cohérence visuelle.

### Fichiers CSS

#### 1. **design-system.css**
- **Rôle :** Design system principal avec tokens, composants et utilitaires
- **Sections principales :**
  - **TOKENS - COULEURS :** Variables CSS pour couleurs primaires, secondaires, neutres, sémantiques
  - **THÈME SOMBRE :** Overrides pour le thème sombre
  - **COMPOSANTS :** Boutons, Cards, Formulaires, Alerts, Badges, Navbar
  - **UTILITAIRES :** Gradients, Icônes, Statistiques Cards
  - **ANIMATIONS :** Keyframes et classes d'animation
  - **ACCESSIBILITÉ :** Focus states, contraste amélioré
- **Tokens de breakpoints :** Variables pour responsive design
- **Variables de compatibilité :** `--primary-color`, `--secondary-color`, etc.
- **Note :** Refactoring complet récent - tous les styles navbar extraits de `_Layout.cshtml`

#### 2. **site.css**
- **Rôle :** Styles globaux et overrides
- **Contenu :**
  - Styles de base (html, body)
  - Focus states améliorés
  - Styles de tableaux
  - Hero section
  - Responsive adjustments

### Classes Utilitaires Disponibles

#### Gradients
- `.bg-gradient-primary` - Gradient primaire
- `.bg-gradient-secondary` - Gradient secondaire
- `.bg-gradient-success` - Gradient succès
- `.bg-gradient-danger` - Gradient danger
- `.bg-gradient-warning` - Gradient avertissement
- `.bg-gradient-info` - Gradient info
- `.bg-gradient-purple` - Gradient violet
- `.bg-gradient-hero` - Gradient hero section
- `.bg-gradient-primary-light` - Gradient primaire avec opacité
- `.bg-gradient-success-light` - Gradient succès avec opacité
- `.bg-gradient-danger-light` - Gradient danger avec opacité

#### Icônes
- `.icon-primary`, `.icon-secondary`, `.icon-success`, `.icon-danger`, `.icon-warning`, `.icon-info` - Couleurs
- `.icon-sm`, `.icon-md`, `.icon-lg`, `.icon-xl`, `.icon-2xl` - Tailles
- `.icon-decorative`, `.icon-decorative-sm`, `.icon-decorative-lg` - Icônes décoratives

#### Statistiques Cards
- `.stat-card` - Carte de statistique de base
- `.stat-card-icon` - Icône dans la carte
- `.stat-card-value` - Valeur dans la carte
- `.stat-card-label` - Label dans la carte

### JavaScript

#### 1. **site.js**
- Scripts globaux de l'application
- Auto-hide des alerts après 5 secondes
- Initialisation des tooltips Bootstrap
- Vérifications de chargement jQuery et Bootstrap

#### 2. **datatables-init.js**
- Initialisation automatique de DataTables
- Configuration par défaut avec traduction française inline
- Configurations spécifiques par tableau
- Support AOS (Animate On Scroll)

---

## ⚙️ CONFIGURATION

### 1. **Program.cs**
- **Rôle :** Configuration de l'application et du pipeline HTTP
- **Configuration principale :**
  - Entity Framework Core avec SQL Server
  - Services (IUserService, IMedecinService, IRendezVousService, IPdfService)
  - Session (pour authentification simple)
  - CORS (configuré pour développement et production)
  - Controllers avec protection CSRF globale
  - Middleware pipeline (Exception handling → HTTPS → Static Files → Routing → CORS → Session → Authorization → Endpoints)

### 2. **appsettings.json**
- **ConnectionStrings :** `DefaultConnection` - SQL Server LocalDB
- **AllowedHosts :** `*`

### 3. **appsettings.Development.json**
- Fichier vide (configuration spécifique développement si nécessaire)

### 4. **Properties/launchSettings.json**
- **Profils de lancement :**
  - `http` - http://localhost:5164
  - `https` - https://localhost:7086;http://localhost:5164
  - `IIS Express` - http://localhost:15377, https://localhost:44322

### 5. **HealthTrack.csproj**
- **TargetFramework :** net8.0
- **Nullable :** enable
- **ImplicitUsings :** enable
- **Packages NuGet :**
  - Microsoft.EntityFrameworkCore.SqlServer (8.0.8)
  - Microsoft.EntityFrameworkCore.Tools (8.0.8)
  - Microsoft.EntityFrameworkCore.Design (8.0.8)
  - QuestPDF (2025.7.4)

---

## 🗄️ BASE DE DONNÉES

### Contexte EF Core

#### **ApplicationDbContext.cs**
- **DbSets :**
  - `Users` - Utilisateurs
  - `Medecins` - Médecins
  - `Patients` - Patients
  - `RendezVous` - Rendez-vous
  - `DossiersPatients` - Dossiers médicaux
- **Configuration :**
  - Relations One-to-One et One-to-Many
  - Indexes pour performance (Email, CIN, DateRendezVous, DateConsultation, etc.)
  - Indexes composites pour requêtes fréquentes
  - Précision des decimal (Taille, Poids, IMC, Temperature, HbA1c, Cholesterol)
  - DeleteBehavior.Restrict pour éviter les suppressions en cascade

### Migrations

#### 1. **20251101092549_InitialCreate.cs**
- Création initiale de la base de données
- Tables : Users, Medecins, Patients, RendezVous

#### 2. **20251205190131_AddCoordinatesToMedecin.cs**
- Ajout des colonnes `Latitude` et `Longitude` à la table `Medecins`

#### 3. **20251205205409_AddDossierPatient.cs**
- Création de la table `DossiersPatients`
- Toutes les colonnes avec contraintes et indexes
- Relations avec RendezVous, Medecin, Patient

---

## 🛠️ HELPERS

### **RendezVousStatusValidator.cs**
- **Rôle :** Validation des statuts de rendez-vous
- **Méthodes :**
  - `IsValidStatus(string? status)` - Vérifie si un statut est valide
  - `GetValidStatuses()` - Retourne la liste des statuts valides (IReadOnlyList)
  - `GetDefaultStatus()` - Retourne le statut par défaut ("En attente")
  - `NormalizeStatus(string? status)` - Normalise un statut (retourne le statut valide correspondant)
- **Statuts valides :** "En attente", "Confirmé", "Annulé", "Terminé"
- **Constantes publiques :** `EnAttente`, `Confirme`, `Annule`, `Termine`

---

## 📦 WWWROOT

### Structure

```
wwwroot/
├── css/
│   ├── design-system.css    # Design system principal
│   └── site.css              # Styles globaux
├── js/
│   ├── datatables-init.js    # Initialisation DataTables
│   └── site.js               # Scripts globaux
├── favicon.ico               # Icône du site
└── uploads/                  # Dossier pour fichiers uploadés
    └── attestations/         # Attestations des médecins
---

## 🔐 SÉCURITÉ

### Authentification
- **Méthode :** Session simple (pas d'Identity)
- **Vérification :** Rôle stocké en session (`UserRole`)
- **Protection CSRF :** `AutoValidateAntiforgeryTokenAttribute` global

### Validation
- Validation des fichiers uploadés (taille, type)
- Validation des statuts avec `RendezVousStatusValidator`
- Validation des paramètres null dans les services

---

## 📊 STATISTIQUES DU PROJET

- **Contrôleurs :** 6 fichiers
- **Modèles :** 5 fichiers
- **Services :** 8 fichiers (4 interfaces + 4 implémentations)
- **Vues :** 18 fichiers
- **Migrations :** 3 migrations principales + fichiers Designer
- **Helpers :** 1 fichier
- **CSS :** 2 fichiers (design-system.css, site.css)
- **JavaScript :** 2 fichiers (datatables-init.js, site.js)

---

## 🔗 RESSOURCES

- **Fichier projet :** `HealthTrack.csproj`
- **Point d'entrée :** `Program.cs`
