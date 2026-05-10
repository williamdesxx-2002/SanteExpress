using Microsoft.EntityFrameworkCore;
using SanteExpress.Models;

namespace SanteExpress.Services
{
    public class AppDbContext : DbContext
    {
        public DbSet<Utilisateur> Utilisateurs { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Medecin> Medecins { get; set; }
        public DbSet<Specialite> Specialites { get; set; }
        public DbSet<Disponibilite> Disponibilites { get; set; }
        public DbSet<MotifConsultation> MotifsConsultation { get; set; }
        public DbSet<DemandeRDV> DemandesRDV { get; set; }
        public DbSet<RendezVous> RendezVous { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=santeexpress.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Utilisateur>()
                .HasIndex(u => u.Email).IsUnique();

            modelBuilder.Entity<Patient>()
                .HasOne(p => p.Utilisateur)
                .WithOne(u => u.Patient)
                .HasForeignKey<Patient>(p => p.UtilisateurId);

            modelBuilder.Entity<Medecin>()
                .HasOne(m => m.Utilisateur)
                .WithOne(u => u.Medecin)
                .HasForeignKey<Medecin>(m => m.UtilisateurId);

            modelBuilder.Entity<RendezVous>()
                .HasOne(r => r.Patient)
                .WithMany(p => p.RendezVous)
                .HasForeignKey(r => r.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RendezVous>()
                .HasOne(r => r.Medecin)
                .WithMany(m => m.RendezVous)
                .HasForeignKey(r => r.MedecinId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
