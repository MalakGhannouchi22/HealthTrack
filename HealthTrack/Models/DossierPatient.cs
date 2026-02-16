using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthTrack.Models
{
    public class DossierPatient
    {
        [Key]
        public int DossierID { get; set; }

        [Required]
        public int RendezVousID { get; set; }

        [Required]
        public int MedecinID { get; set; }

        [Required]
        public int PatientID { get; set; }

        [Required]
        [MaxLength(200)]
        public string NomComplet { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? NumeroDossier { get; set; }

        [Required]
        public int Age { get; set; }

        [Required]
        [MaxLength(20)]
        public string Sexe { get; set; } = string.Empty;

        [Required]
        public DateTime DateConsultation { get; set; }

        [Required]
        public decimal Taille { get; set; } // en cm

        [Required]
        public decimal Poids { get; set; } // en kg

        public decimal? IMC { get; set; }

        [Required]
        [MaxLength(50)]
        public string TensionArterielle { get; set; } = string.Empty; // Ex: "120/80"

        [Required]
        public int FrequenceCardiaque { get; set; } // bpm

        [Required]
        public decimal Temperature { get; set; } // °C

        public decimal? HbA1c { get; set; } // %

        public decimal? Cholesterol { get; set; } // mg/dL

        [Required]
        [MaxLength(1000)]
        public string Allergies { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Diagnostic { get; set; }

        [MaxLength(2000)]
        public string? Traitement { get; set; }

        [MaxLength(2000)]
        public string? Notes { get; set; }

        public DateTime DateAjout { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("RendezVousID")]
        public virtual RendezVous RendezVous { get; set; } = null!;

        [ForeignKey("MedecinID")]
        public virtual Medecin Medecin { get; set; } = null!;

        [ForeignKey("PatientID")]
        public virtual Patient Patient { get; set; } = null!;
    }
}

