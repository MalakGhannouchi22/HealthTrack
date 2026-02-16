using HealthTrack.Models;

namespace HealthTrack.Services
{
    /// <summary>
    /// Interface pour le service de gestion des médecins
    /// </summary>
    public interface IMedecinService
    {
        /// <summary>
        /// Crée un nouveau profil médecin
        /// </summary>
        Task<Medecin> CreateMedecinAsync(Medecin medecin);

        /// <summary>
        /// Récupère les médecins en attente de validation
        /// </summary>
        Task<List<Medecin>> GetMedecinsEnAttenteAsync();

        /// <summary>
        /// Récupère un médecin par son ID
        /// </summary>
        Task<Medecin?> GetMedecinByIdAsync(int id);

        /// <summary>
        /// Met à jour le statut de validation d'un médecin
        /// </summary>
        /// <param name="medecinId">ID du médecin</param>
        /// <param name="valide">True pour valider, False pour invalider</param>
        /// <returns>True si la mise à jour réussit, False sinon</returns>
        Task<bool> UpdateMedecinValidationAsync(int medecinId, bool valide);

        /// <summary>
        /// Récupère tous les médecins validés
        /// </summary>
        Task<List<Medecin>> GetMedecinsValidesAsync();
    }
}

