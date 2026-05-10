# 🏥 Santé Express — Application WPF C#
### Système de Gestion de Rendez-vous Médicaux

---

## ⚙️ Prérequis

- **Visual Studio 2022** (ou JetBrains Rider)
- **.NET 8 SDK** — https://dotnet.microsoft.com/download
- Aucune installation SQL Server nécessaire (SQLite intégré)

---

## 🚀 Installation & Démarrage

```bash
# 1. Ouvrir le dossier SanteExpress dans Visual Studio
# 2. Restaurer les packages NuGet (automatique)
# 3. Lancer avec F5 ou Ctrl+F5
```

La base de données SQLite (`santeexpress.db`) est **créée automatiquement** 
au premier démarrage dans le dossier d'exécution.

---

## 🔐 Comptes de démonstration

| Rôle | Email | Mot de passe |
|---|---|---|
| **Administrateur** | admin@santeexpress.com | Admin@123 |
| **Secrétaire** | secretaire@santeexpress.com | Sec@123 |
| **Médecin (Généraliste)** | dr.martin@santeexpress.com | Med@123 |
| **Médecin (Cardiologue)** | dr.leblanc@santeexpress.com | Med@123 |
| **Patient** | patient@santeexpress.com | Patient@123 |

---

## 📁 Structure du projet

```
SanteExpress/
├── Models/
│   └── Models.cs              ← Entités (Utilisateur, Patient, Médecin, RDV...)
├── Services/
│   ├── AppDbContext.cs         ← EF Core / SQLite
│   ├── DatabaseService.cs      ← Initialisation + données démo
│   ├── AuthService.cs          ← Authentification BCrypt
│   └── RdvService.cs           ← Logique métier RDV
├── Views/
│   ├── LoginView.xaml          ← Page de connexion (style Figma)
│   ├── RegisterView.xaml       ← Inscription patient
│   ├── AdminDashboardView.xaml ← Dashboard Admin / Secrétaire
│   ├── PatientDashboardView.xaml ← Espace patient
│   └── MedecinDashboardView.xaml ← Espace médecin
├── Resources/
│   └── Styles.xaml             ← Styles globaux WPF
└── App.xaml                    ← Point d'entrée
```

---

## 🎨 Interfaces par rôle

### 👤 Patient
- Tableau de bord avec prochains RDV
- Formulaire de demande de rendez-vous
- Historique complet des consultations
- Notifications de confirmation

### 👨‍⚕️ Médecin
- Planning journalier/hebdomadaire
- Gestion des disponibilités par créneau
- Vue du profil professionnel

### 🏥 Administrateur / Secrétaire
- Dashboard KPI (RDV du jour, demandes en attente...)
- Liste des demandes avec confirmation de créneau
- Planning consolidé de tous les médecins
- Gestion de l'équipe médicale

---

## 🛠️ Technologies utilisées

| Composant | Technologie |
|---|---|
| Langage | C# .NET 8 |
| Interface | WPF (XAML) |
| Base de données | SQLite |
| ORM | Entity Framework Core 8 |
| Sécurité | BCrypt.Net (hashage mdp) |

---

## 📦 Packages NuGet

```xml
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="8.0.0" />
<PackageReference Include="BCrypt.Net-Next" Version="4.0.3" />
```

---

*Projet académique — Ingénierie Informatique — Dr. AFFANE*
