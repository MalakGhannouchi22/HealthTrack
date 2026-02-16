using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthTrack.Models
{
    public class User
    {
        [Key]
        public int UserID { get; set; }

        [Required]
        [MaxLength(50)]
        public string Role { get; set; } = string.Empty; // Admin, Medecin, Patient

        [Required]
        [MaxLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Prenom { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Num_Tel { get; set; }

        [Required]
        [MaxLength(500)]
        public string MotDePasse { get; set; } = string.Empty; // Sans hachage comme demandé

        // Navigation properties
        public virtual Medecin? Medecin { get; set; }
        public virtual Patient? Patient { get; set; }
    }
}

