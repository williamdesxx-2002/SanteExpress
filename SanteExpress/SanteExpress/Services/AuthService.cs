using Microsoft.EntityFrameworkCore;
using SanteExpress.Models;

namespace SanteExpress.Services
{
    public static class AuthService
    {
        public static Utilisateur? Login(string email, string password)
        {
            using var db = new AppDbContext();
            var user = db.Utilisateurs
                .Include(u => u.Patient)
                .Include(u => u.Medecin)
                .FirstOrDefault(u => u.Email == email && u.Actif);

            if (user == null) return null;
            if (!BCrypt.Net.BCrypt.Verify(password, user.MotDePasseHash)) return null;

            return user;
        }

        public static bool Register(string nom, string prenom, string email, string password,
            DateTime dateNaissance, Sexe sexe, string telephone, string adresse)
        {
            using var db = new AppDbContext();
            if (db.Utilisateurs.Any(u => u.Email == email)) return false;

            var user = new Utilisateur
            {
                Nom = nom,
                Prenom = prenom,
                Email = email,
                MotDePasseHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = Role.Patient
            };
            db.Utilisateurs.Add(user);
            db.SaveChanges();

            var count = db.Patients.Count() + 1;
            db.Patients.Add(new Patient
            {
                UtilisateurId = user.Id,
                DateNaissance = dateNaissance,
                Sexe = sexe,
                Telephone = telephone,
                Adresse = adresse,
                NumeroPatient = $"PAT-{count:D3}"
            });
            db.SaveChanges();
            return true;
        }

        public static (bool success, string message) RegisterMedecin(
            string nom,
            string prenom,
            string email,
            string password,
            int specialiteId,
            string numeroOrdre,
            string cabinet,
            int experience)
        {
            using var db = new AppDbContext();

            if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(prenom))
                return (false, "Nom et prénom sont obligatoires.");

            if (string.IsNullOrWhiteSpace(email))
                return (false, "Email obligatoire.");

            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
                return (false, "Le mot de passe doit contenir au moins 6 caractères.");

            if (db.Utilisateurs.Any(u => u.Email == email))
                return (false, "Cet email est déjà utilisé.");

            if (!db.Specialites.Any(s => s.Id == specialiteId))
                return (false, "Spécialité invalide.");

            var user = new Utilisateur
            {
                Nom = nom.Trim(),
                Prenom = prenom.Trim(),
                Email = email.Trim(),
                MotDePasseHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = Role.Medecin
            };
            db.Utilisateurs.Add(user);
            db.SaveChanges();

            var medecin = new Medecin
            {
                UtilisateurId = user.Id,
                SpecialiteId = specialiteId,
                NumeroOrdre = numeroOrdre.Trim(),
                Cabinet = cabinet.Trim(),
                Experience = Math.Max(0, experience)
            };
            db.Medecins.Add(medecin);
            db.SaveChanges();

            return (true, "Médecin créé avec succès.");
        }

        public static (bool success, string message) UpdateMedecin(
            int medecinId,
            string nom,
            string prenom,
            string email,
            int specialiteId,
            string numeroOrdre,
            string cabinet,
            int experience,
            string? newPassword = null)
        {
            using var db = new AppDbContext();
            var medecin = db.Medecins
                .Include(m => m.Utilisateur)
                .FirstOrDefault(m => m.Id == medecinId);

            if (medecin == null || medecin.Utilisateur == null)
                return (false, "Médecin introuvable.");

            if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(prenom))
                return (false, "Nom et prénom sont obligatoires.");

            if (string.IsNullOrWhiteSpace(email))
                return (false, "Email obligatoire.");

            if (!db.Specialites.Any(s => s.Id == specialiteId))
                return (false, "Spécialité invalide.");

            var emailUsed = db.Utilisateurs.Any(u => u.Email == email.Trim() && u.Id != medecin.UtilisateurId);
            if (emailUsed)
                return (false, "Cet email est déjà utilisé.");

            medecin.Utilisateur.Nom = nom.Trim();
            medecin.Utilisateur.Prenom = prenom.Trim();
            medecin.Utilisateur.Email = email.Trim();

            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                if (newPassword.Length < 6)
                    return (false, "Le nouveau mot de passe doit contenir au moins 6 caractères.");
                medecin.Utilisateur.MotDePasseHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            }

            medecin.SpecialiteId = specialiteId;
            medecin.NumeroOrdre = numeroOrdre.Trim();
            medecin.Cabinet = cabinet.Trim();
            medecin.Experience = Math.Max(0, experience);

            db.SaveChanges();
            return (true, "Médecin modifié avec succès.");
        }

        public static (bool success, string message) DesactiverMedecin(int medecinId)
        {
            using var db = new AppDbContext();
            var medecin = db.Medecins
                .Include(m => m.Utilisateur)
                .FirstOrDefault(m => m.Id == medecinId);

            if (medecin == null || medecin.Utilisateur == null)
                return (false, "Médecin introuvable.");

            medecin.Utilisateur.Actif = false;
            db.SaveChanges();
            return (true, "Médecin désactivé (suppression logique).");
        }

        public static (bool success, string message) SupprimerMedecinDefinitif(int medecinId)
        {
            using var db = new AppDbContext();
            var medecin = db.Medecins
                .Include(m => m.Utilisateur)
                .FirstOrDefault(m => m.Id == medecinId);

            if (medecin == null || medecin.Utilisateur == null)
                return (false, "Médecin introuvable.");

            var hasRdv = db.RendezVous.Any(r => r.MedecinId == medecinId);
            if (hasRdv)
                return (false, "Suppression définitive impossible: ce médecin a des rendez-vous.");

            db.Medecins.Remove(medecin);
            db.Utilisateurs.Remove(medecin.Utilisateur);
            db.SaveChanges();
            return (true, "Médecin supprimé définitivement.");
        }
    }

    public static class SessionService
    {
        public static Utilisateur? CurrentUser { get; private set; }

        public static void SetUser(Utilisateur user) => CurrentUser = user;
        public static void Logout() => CurrentUser = null;
    }
}
