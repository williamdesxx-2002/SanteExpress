using Microsoft.EntityFrameworkCore;
using SanteExpress.Models;

namespace SanteExpress.Services
{
    public static class RdvService
    {
        public static List<RendezVous> GetPlanningGeneral(DateTime? from = null, DateTime? to = null)
        {
            using var db = new AppDbContext();
            var start = (from ?? DateTime.Today).Date;
            var end = (to ?? DateTime.Today.AddDays(30)).Date.AddDays(1);

            return db.RendezVous
                .Include(r => r.Patient).ThenInclude(p => p!.Utilisateur)
                .Include(r => r.Medecin).ThenInclude(m => m!.Utilisateur)
                .Include(r => r.Medecin).ThenInclude(m => m!.Specialite)
                .Where(r => r.DateHeure >= start && r.DateHeure < end)
                .OrderBy(r => r.DateHeure)
                .ToList();
        }

        public static List<DemandeRDV> GetDemandesEnAttente()
        {
            using var db = new AppDbContext();
            return db.DemandesRDV
                .Include(d => d.Patient).ThenInclude(p => p!.Utilisateur)
                .Include(d => d.Specialite)
                .Include(d => d.Medecin).ThenInclude(m => m!.Utilisateur)
                .Where(d => d.StatutDemande == StatutRDV.EnAttente)
                .OrderByDescending(d => d.DateSoumission)
                .ToList();
        }

        public static List<RendezVous> GetRdvDuJour()
        {
            using var db = new AppDbContext();
            var today = DateTime.Today;
            return db.RendezVous
                .Include(r => r.Patient).ThenInclude(p => p!.Utilisateur)
                .Include(r => r.Medecin).ThenInclude(m => m!.Utilisateur)
                .Include(r => r.Medecin).ThenInclude(m => m!.Specialite)
                .Where(r => r.DateHeure.Date == today && r.StatutRDV == StatutRDV.Confirme)
                .OrderBy(r => r.DateHeure)
                .ToList();
        }

        public static List<RendezVous> GetRdvPatient(int patientId)
        {
            using var db = new AppDbContext();
            return db.RendezVous
                .Include(r => r.Medecin).ThenInclude(m => m!.Utilisateur)
                .Include(r => r.Medecin).ThenInclude(m => m!.Specialite)
                .Where(r => r.PatientId == patientId)
                .OrderByDescending(r => r.DateHeure)
                .ToList();
        }

        public static List<RendezVous> GetRdvMedecin(int medecinId)
        {
            using var db = new AppDbContext();
            return db.RendezVous
                .Include(r => r.Patient).ThenInclude(p => p!.Utilisateur)
                .Where(r => r.MedecinId == medecinId)
                .OrderBy(r => r.DateHeure)
                .ToList();
        }

        public static void SoumettreDemandeRDV(int patientId, int? specialiteId, int? medecinId,
            string motif, string creneauxSouhaites)
        {
            using var db = new AppDbContext();
            db.DemandesRDV.Add(new DemandeRDV
            {
                PatientId = patientId,
                SpecialiteId = specialiteId,
                MedecinId = medecinId,
                Motif = motif,
                CreneauxSouhaites = creneauxSouhaites,
                StatutDemande = StatutRDV.EnAttente
            });
            db.SaveChanges();
        }

        public static bool ConfirmerRdv(int demandeId, int medecinId, DateTime dateHeure, string notes = "")
        {
            using var db = new AppDbContext();
            var demande = db.DemandesRDV
                .Include(d => d.Patient).ThenInclude(p => p!.Utilisateur)
                .FirstOrDefault(d => d.Id == demandeId);
            if (demande == null) return false;

            // Vérifier conflit (chevauchement) - calcul en mémoire (SQLite/EF ne traduit pas tout)
            var newStart = dateHeure;
            var newEnd = dateHeure.AddMinutes(30);
            var dayStart = dateHeure.Date;
            var dayEnd = dayStart.AddDays(1);

            var existingForDay = db.RendezVous
                .Where(r => r.MedecinId == medecinId
                            && r.StatutRDV == StatutRDV.Confirme
                            && r.DateHeure >= dayStart
                            && r.DateHeure < dayEnd)
                .ToList();

            bool conflit = existingForDay.Any(r =>
            {
                var existingStart = r.DateHeure;
                var existingEnd = r.DateHeure.AddMinutes(r.DureeMinutes);
                return newStart < existingEnd && existingStart < newEnd;
            });
            if (conflit) return false;

            var rdv = new RendezVous
            {
                DemandeId = demandeId,
                PatientId = demande.PatientId,
                MedecinId = medecinId,
                DateHeure = dateHeure,
                Notes = notes,
                StatutRDV = StatutRDV.Confirme
            };
            db.RendezVous.Add(rdv);
            demande.StatutDemande = StatutRDV.Confirme;
            db.SaveChanges();

            // Notifications
            var patientUserId = demande.Patient?.UtilisateurId;
            var medecinUserId = db.Medecins
                .Where(m => m.Id == medecinId)
                .Select(m => m.UtilisateurId)
                .FirstOrDefault();

            if (patientUserId is null || patientUserId.Value <= 0 || medecinUserId <= 0) return true;
            db.Notifications.AddRange(
                new Notification
                {
                    UtilisateurId = patientUserId.Value,
                    RendezVousId = rdv.Id,
                    Message = $"Votre rendez-vous a été confirmé pour le {dateHeure:dd/MM/yyyy à HH:mm}."
                },
                new Notification
                {
                    UtilisateurId = medecinUserId,
                    RendezVousId = rdv.Id,
                    Message = $"Nouveau rendez-vous programmé le {dateHeure:dd/MM/yyyy à HH:mm}."
                }
            );
            db.SaveChanges();
            return true;
        }

        public static void AnnulerRdv(int rdvId)
        {
            using var db = new AppDbContext();
            var rdv = db.RendezVous.Find(rdvId);
            if (rdv != null)
            {
                rdv.StatutRDV = StatutRDV.Annule;
                db.SaveChanges();
            }
        }

        public static List<Notification> GetNotificationsNonLues(int utilisateurId)
        {
            using var db = new AppDbContext();
            return db.Notifications
                .Where(n => n.UtilisateurId == utilisateurId && !n.Lu)
                .OrderByDescending(n => n.DateEnvoi)
                .ToList();
        }

        public static void MarquerNotifLue(int notifId)
        {
            using var db = new AppDbContext();
            var n = db.Notifications.Find(notifId);
            if (n != null) { n.Lu = true; db.SaveChanges(); }
        }

        public static List<Medecin> GetMedecins()
        {
            using var db = new AppDbContext();
            return db.Medecins
                .Include(m => m.Utilisateur)
                .Include(m => m.Specialite)
                .Where(m => m.Utilisateur!.Actif)
                .ToList();
        }

        public static List<Specialite> GetSpecialites()
        {
            using var db = new AppDbContext();
            return db.Specialites.ToList();
        }

        public static List<MotifConsultation> GetMotifs()
        {
            using var db = new AppDbContext();
            return db.MotifsConsultation.ToList();
        }

        // Stats dashboard
        public static (int rdvAujourdhui, int enAttente, int annules, int medecins) GetStats()
        {
            using var db = new AppDbContext();
            var today = DateTime.Today;
            return (
                db.RendezVous.Count(r => r.DateHeure.Date == today && r.StatutRDV == StatutRDV.Confirme),
                db.DemandesRDV.Count(d => d.StatutDemande == StatutRDV.EnAttente),
                db.RendezVous.Count(r => r.StatutRDV == StatutRDV.Annule && r.DateHeure.Date == today),
                db.Medecins.Count(m => m.Utilisateur!.Actif)
            );
        }
    }
}
