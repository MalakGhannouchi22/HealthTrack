using HealthTrack.Models;

namespace HealthTrack.Services
{
    /// <summary>
    /// Interface pour le service de gestion des utilisateurs
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Authentifie un utilisateur avec son email et mot de passe
        /// </summary>
        /// <param name="email">Email de l'utilisateur</param>
        /// <param name="password">Mot de passe en texte clair</param>
        /// <returns>L'utilisateur si l'authentification réussit, null sinon</returns>
        Task<User?> AuthenticateAsync(string email, string password);

        /// <summary>
        /// Crée un nouvel utilisateur (le mot de passe sera hashé automatiquement)
        /// </summary>
        /// <param name="user">L'utilisateur à créer</param>
        /// <returns>L'utilisateur créé avec son ID</returns>
        Task<User> CreateUserAsync(User user);

        /// <summary>
        /// Vérifie si un utilisateur existe avec l'email donné
        /// </summary>
        /// <param name="email">Email à vérifier</param>
        /// <returns>True si l'email existe, False sinon</returns>
        Task<bool> UserExistsAsync(string email);
    }
}

