using HealthTrack.Models;

namespace HealthTrack.Services
{
    /// <summary>
    /// Interface pour le service de gestion des rendez-vous
    /// </summary>
    public interface IRendezVousService
    {
        /// <summary>
        /// Crée un nouveau rendez-vous
        /// </summary>
        Task<RendezVous> CreateRendezVousAsync(RendezVous rendezVous);

        /// <summary>
        /// Récupère tous les rendez-vous d'un médecin
        /// </summary>
        Task<List<RendezVous>> GetRendezVousByMedecinAsync(int medecinId);

        /// <summary>
        /// Récupère tous les rendez-vous d'un patient
        /// </summary>
        Task<List<RendezVous>> GetRendezVousByPatientAsync(int patientId);

        /// <summary>
        /// Récupère un rendez-vous par son ID
        /// </summary>
        Task<RendezVous?> GetRendezVousByIdAsync(int id);

        /// <summary>
        /// Met à jour le statut d'un rendez-vous
        /// </summary>
        /// <param name="rendezVousId">ID du rendez-vous</param>
        /// <param name="statut">Nouveau statut (doit être valide : En attente, Confirmé, Annulé, Terminé)</param>
        /// <returns>True si la mise à jour réussit, False sinon</returns>
        /// <exception cref="ArgumentException">Si le statut n'est pas valide</exception>
        Task<bool> UpdateRendezVousStatutAsync(int rendezVousId, string statut);
    }
}

