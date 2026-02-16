using System;
using System.Collections.Generic;
using System.Linq;

namespace HealthTrack.Helpers
{
    /// <summary>
    /// Helper pour valider les statuts de rendez-vous
    /// </summary>
    public static class RendezVousStatusValidator
    {
        // Constantes pour les statuts valides
        public const string EnAttente = "En attente";
        public const string Confirme = "Confirmé";
        public const string Annule = "Annulé";
        public const string Termine = "Terminé";

        private static readonly string[] ValidStatuses = { EnAttente, Confirme, Annule, Termine };

        /// <summary>
        /// Obtient le statut par défaut
        /// </summary>
        /// <returns>Le statut par défaut ("En attente")</returns>
        public static string GetDefaultStatus() => EnAttente;

        /// <summary>
        /// Vérifie si un statut de rendez-vous est valide (comparaison insensible à la casse)
        /// </summary>
        /// <param name="status">Le statut à valider</param>
        /// <returns>True si le statut est valide, False sinon</returns>
        public static bool IsValidStatus(string? status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return false;

            return ValidStatuses.Contains(status, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Obtient la liste des statuts valides (en lecture seule)
        /// </summary>
        /// <returns>Une liste en lecture seule contenant tous les statuts valides</returns>
        public static IReadOnlyList<string> GetValidStatuses()
        {
            return Array.AsReadOnly(ValidStatuses);
        }

        /// <summary>
        /// Normalise un statut (retourne le statut valide correspondant ou null si invalide)
        /// </summary>
        /// <param name="status">Le statut à normaliser</param>
        /// <returns>Le statut normalisé ou null si invalide</returns>
        public static string? NormalizeStatus(string? status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return null;

            return ValidStatuses.FirstOrDefault(s => 
                string.Equals(s, status, StringComparison.OrdinalIgnoreCase));
        }
    }
}
