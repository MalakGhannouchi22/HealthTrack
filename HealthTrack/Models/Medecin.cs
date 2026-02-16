using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthTrack.Models
{
    public class Medecin
    {
        [Key]
        public int MedecinID { get; set; }

        [Required]
        public int UserID { get; set; }

        [Required]
        [MaxLength(100)]
        public string Specialite { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string CIN { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Attestation { get; set; } // Chemin vers le fichier uploadé

        public bool Valide { get; set; } = false; // Statut de validation par l'admin

        // Coordonnées géographiques
        
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        // Navigation properties
        [ForeignKey("UserID")]
        public virtual User User { get; set; } = null!;
        public virtual ICollection<RendezVous> RendezVous { get; set; } = new List<RendezVous>();
    }
}

