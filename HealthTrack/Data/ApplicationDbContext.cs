using Microsoft.EntityFrameworkCore;
using HealthTrack.Models;

namespace HealthTrack.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Medecin> Medecins { get; set; } = null!;
        public DbSet<Patient> Patients { get; set; } = null!;
        public DbSet<RendezVous> RendezVous { get; set; } = null!;
        public DbSet<DossierPatient> DossiersPatients { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration des relations
            modelBuilder.Entity<Medecin>()
                .HasOne(m => m.User)
                .WithOne(u => u.Medecin)
                .HasForeignKey<Medecin>(m => m.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Patient>()
                .HasOne(p => p.User)
                .WithOne(u => u.Patient)
                .HasForeignKey<Patient>(p => p.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RendezVous>()
                .HasOne(r => r.Medecin)
                .WithMany(m => m.RendezVous)
                .HasForeignKey(r => r.MedecinID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RendezVous>()
                .HasOne(r => r.Patient)
                .WithMany(p => p.RendezVous)
                .HasForeignKey(r => r.PatientID)
                .OnDelete(DeleteBehavior.Restrict);

            // Index pour améliorer les performances
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Medecin>()
                .HasIndex(m => m.CIN)
                .IsUnique();

            // Index pour améliorer les performances des requêtes fréquentes
            modelBuilder.Entity<RendezVous>()
                .HasIndex(r => r.DateRendezVous);

            modelBuilder.Entity<RendezVous>()
                .HasIndex(r => new { r.MedecinID, r.DateRendezVous });

            modelBuilder.Entity<DossierPatient>()
                .HasIndex(d => d.DateConsultation);

            modelBuilder.Entity<DossierPatient>()
                .HasIndex(d => new { d.MedecinID, d.DateConsultation });

            modelBuilder.Entity<DossierPatient>()
                .HasIndex(d => new { d.PatientID, d.DateConsultation });

            // Configuration DossierPatient
            modelBuilder.Entity<DossierPatient>()
                .HasOne(d => d.RendezVous)
                .WithMany()
                .HasForeignKey(d => d.RendezVousID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DossierPatient>()
                .HasOne(d => d.Medecin)
                .WithMany()
                .HasForeignKey(d => d.MedecinID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DossierPatient>()
                .HasOne(d => d.Patient)
                .WithMany()
                .HasForeignKey(d => d.PatientID)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuration de la précision pour les propriétés decimal de DossierPatient
            modelBuilder.Entity<DossierPatient>()
                .Property(d => d.Taille)
                .HasPrecision(5, 2); // Ex: 180.50 cm

            modelBuilder.Entity<DossierPatient>()
                .Property(d => d.Poids)
                .HasPrecision(5, 2); // Ex: 75.50 kg

            modelBuilder.Entity<DossierPatient>()
                .Property(d => d.IMC)
                .HasPrecision(5, 2); // Ex: 23.45

            modelBuilder.Entity<DossierPatient>()
                .Property(d => d.Temperature)
                .HasPrecision(4, 1); // Ex: 37.5 °C

            modelBuilder.Entity<DossierPatient>()
                .Property(d => d.HbA1c)
                .HasPrecision(5, 2); // Ex: 6.50 %

            modelBuilder.Entity<DossierPatient>()
                .Property(d => d.Cholesterol)
                .HasPrecision(6, 2); // Ex: 200.50 mg/dL
        }
    }
}
