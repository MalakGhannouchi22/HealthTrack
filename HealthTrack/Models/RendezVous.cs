using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthTrack.Models
{
    public class RendezVous
    {
        [Key]
        public int RendezVousID { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime DateRendezVous { get; set; }

        [Required]
        public int MedecinID { get; set; }

        [Required]
        public int PatientID { get; set; }

        [Required]
        [MaxLength(50)]
        public string Statut { get; set; } = "En attente"; // En attente, Confirmé, Annulé, Terminé

        // Navigation properties
        [ForeignKey("MedecinID")]
        public virtual Medecin Medecin { get; set; } = null!;

        [ForeignKey("PatientID")]
        public virtual Patient Patient { get; set; } = null!;
    }
}

