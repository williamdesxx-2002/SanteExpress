using BCrypt.Net;
using SanteExpress.Models;

namespace SanteExpress.Services
{
    public static class DatabaseService
    {
        public static void Initialize()
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
            SeedData(db);
        }

        private static void SeedData(AppDbContext db)
        {
            if (db.Utilisateurs.Any()) return;

            // Spécialités
            var specialites = new[]
            {
                new Specialite { Libelle = "Médecine Générale", Description = "Soins primaires" },
                new Specialite { Libelle = "Cardiologie", Description = "Maladies du cœur" },
                new Specialite { Libelle = "Pédiatrie", Description = "Santé des enfants" },
                new Specialite { Libelle = "Gynécologie", Description = "Santé féminine" },
                new Specialite { Libelle = "Ophtalmologie", Description = "Maladies des yeux" },
                new Specialite { Libelle = "Dermatologie", Description = "Maladies de la peau" },
            };
            db.Specialites.AddRange(specialites);
            db.SaveChanges();

            // Motifs
            db.MotifsConsultation.AddRange(
                new MotifConsultation { Libelle = "Consultation de routine", SpecialiteId = 1 },
                new MotifConsultation { Libelle = "Renouvellement d'ordonnance", SpecialiteId = 1 },
                new MotifConsultation { Libelle = "Bilan de santé", SpecialiteId = 1 },
                new MotifConsultation { Libelle = "Douleurs thoraciques", SpecialiteId = 2 },
                new MotifConsultation { Libelle = "Pédiatrie nourrisson", SpecialiteId = 3 }
            );

            // Admin
            var adminUser = new Utilisateur
            {
                Nom = "Admin",
                Prenom = "Système",
                Email = "admin@santeexpress.com",
                MotDePasseHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role = Role.Administrateur
            };
            db.Utilisateurs.Add(adminUser);

            // Secrétaire
            var secUser = new Utilisateur
            {
                Nom = "Dupont",
                Prenom = "Marie",
                Email = "secretaire@santeexpress.com",
                MotDePasseHash = BCrypt.Net.BCrypt.HashPassword("Sec@123"),
                Role = Role.Secretaire
            };
            db.Utilisateurs.Add(secUser);

            // Médecin 1
            var med1User = new Utilisateur
            {
                Nom = "Martin",
                Prenom = "Dr. Pierre",
                Email = "dr.martin@santeexpress.com",
                MotDePasseHash = BCrypt.Net.BCrypt.HashPassword("Med@123"),
                Role = Role.Medecin
            };
            db.Utilisateurs.Add(med1User);

            // Médecin 2
            var med2User = new Utilisateur
            {
                Nom = "Leblanc",
                Prenom = "Dr. Sophie",
                Email = "dr.leblanc@santeexpress.com",
                MotDePasseHash = BCrypt.Net.BCrypt.HashPassword("Med@123"),
                Role = Role.Medecin
            };
            db.Utilisateurs.Add(med2User);

            // Patient demo
            var patUser = new Utilisateur
            {
                Nom = "Kouassi",
                Prenom = "Jean",
                Email = "patient@santeexpress.com",
                MotDePasseHash = BCrypt.Net.BCrypt.HashPassword("Patient@123"),
                Role = Role.Patient
            };
            db.Utilisateurs.Add(patUser);

            db.SaveChanges();

            // Lier médecins
            db.Medecins.Add(new Medecin
            {
                UtilisateurId = med1User.Id,
                SpecialiteId = specialites[0].Id,
                NumeroOrdre = "MG-001",
                Cabinet = "Cabinet A",
                Experience = 10
            });
            db.Medecins.Add(new Medecin
            {
                UtilisateurId = med2User.Id,
                SpecialiteId = specialites[1].Id,
                NumeroOrdre = "CARDIO-002",
                Cabinet = "Cabinet B",
                Experience = 15
            });

            // Lier patient
            db.Patients.Add(new Patient
            {
                UtilisateurId = patUser.Id,
                DateNaissance = new DateTime(1990, 5, 15),
                Sexe = Sexe.Masculin,
                Telephone = "+241 07 00 00 00",
                Adresse = "Franceville, Gabon",
                NumeroPatient = "PAT-001"
            });

            db.SaveChanges();
        }
    }
}
