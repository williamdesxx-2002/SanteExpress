using System;
using System.Collections.Generic;

namespace SanteExpress.Models
{
    public enum Role { Patient, Medecin, Secretaire, Administrateur }
    public enum StatutRDV { EnAttente, Confirme, Annule, Termine, NonHonore }
    public enum Sexe { Masculin, Feminin, Autre }

    public class Utilisateur
    {
        public int Id { get; set; }
        public string Nom { get; set; } = "";
        public string Prenom { get; set; } = "";
        public string Email { get; set; } = "";
        public string MotDePasseHash { get; set; } = "";
        public Role Role { get; set; }
        public DateTime DateInscription { get; set; } = DateTime.Now;
        public bool Actif { get; set; } = true;

        public Patient? Patient { get; set; }
        public Medecin? Medecin { get; set; }
    }

    public class Patient
    {
        public int Id { get; set; }
        public int UtilisateurId { get; set; }
        public DateTime DateNaissance { get; set; }
        public Sexe Sexe { get; set; }
        public string Telephone { get; set; } = "";
        public string Adresse { get; set; } = "";
        public string NumeroPatient { get; set; } = "";

        public Utilisateur? Utilisateur { get; set; }
        public ICollection<RendezVous> RendezVous { get; set; } = new List<RendezVous>();
    }

    public class Specialite
    {
        public int Id { get; set; }
        public string Libelle { get; set; } = "";
        public string Description { get; set; } = "";
        public ICollection<Medecin> Medecins { get; set; } = new List<Medecin>();
    }

    public class Medecin
    {
        public int Id { get; set; }
        public int UtilisateurId { get; set; }
        public int SpecialiteId { get; set; }
        public string NumeroOrdre { get; set; } = "";
        public string Cabinet { get; set; } = "";
        public int Experience { get; set; }

        public Utilisateur? Utilisateur { get; set; }
        public Specialite? Specialite { get; set; }
        public ICollection<Disponibilite> Disponibilites { get; set; } = new List<Disponibilite>();
        public ICollection<RendezVous> RendezVous { get; set; } = new List<RendezVous>();
    }

    public class Disponibilite
    {
        public int Id { get; set; }
        public int MedecinId { get; set; }
        public int JourSemaine { get; set; } // 1=Lundi..7=Dimanche
        public TimeSpan HeureDebut { get; set; }
        public TimeSpan HeureFin { get; set; }
        public int DureeConsultationMinutes { get; set; } = 30;
        public bool Recurrent { get; set; } = true;

        public Medecin? Medecin { get; set; }
    }

    public class MotifConsultation
    {
        public int Id { get; set; }
        public string Libelle { get; set; } = "";
        public int? SpecialiteId { get; set; }
    }

    public class DemandeRDV
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int? SpecialiteId { get; set; }
        public int? MedecinId { get; set; }
        public string Motif { get; set; } = "";
        public string CreneauxSouhaites { get; set; } = "";
        public StatutRDV StatutDemande { get; set; } = StatutRDV.EnAttente;
        public DateTime DateSoumission { get; set; } = DateTime.Now;

        public Patient? Patient { get; set; }
        public Specialite? Specialite { get; set; }
        public Medecin? Medecin { get; set; }
    }

    public class RendezVous
    {
        public int Id { get; set; }
        public int? DemandeId { get; set; }
        public int PatientId { get; set; }
        public int MedecinId { get; set; }
        public DateTime DateHeure { get; set; }
        public int DureeMinutes { get; set; } = 30;
        public StatutRDV StatutRDV { get; set; } = StatutRDV.Confirme;
        public string Notes { get; set; } = "";
        public DateTime DateConfirmation { get; set; } = DateTime.Now;

        public Patient? Patient { get; set; }
        public Medecin? Medecin { get; set; }
        public DemandeRDV? Demande { get; set; }
    }

    public class Notification
    {
        public int Id { get; set; }
        public int UtilisateurId { get; set; }
        public int? RendezVousId { get; set; }
        public string Message { get; set; } = "";
        public DateTime DateEnvoi { get; set; } = DateTime.Now;
        public bool Lu { get; set; } = false;

        public Utilisateur? Utilisateur { get; set; }
    }
}
