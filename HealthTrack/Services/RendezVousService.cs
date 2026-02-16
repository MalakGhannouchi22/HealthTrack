using System;
using Microsoft.EntityFrameworkCore;
using HealthTrack.Data;
using HealthTrack.Models;

namespace HealthTrack.Services
{
    public class RendezVousService : IRendezVousService
    {
        private readonly ApplicationDbContext _context;

        public RendezVousService(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<RendezVous> CreateRendezVousAsync(RendezVous rendezVous)
        {
            if (rendezVous == null)
                throw new ArgumentNullException(nameof(rendezVous));

            _context.RendezVous.Add(rendezVous);
            await _context.SaveChangesAsync();
            return rendezVous;
        }

        public async Task<List<RendezVous>> GetRendezVousByMedecinAsync(int medecinId)
        {
            return await _context.RendezVous
                .Include(r => r.Medecin)
                    .ThenInclude(m => m!.User)
                .Include(r => r.Patient)
                    .ThenInclude(p => p!.User)
                .Where(r => r.MedecinID == medecinId)
                .OrderBy(r => r.DateRendezVous)
                .ToListAsync();
        }

        public async Task<List<RendezVous>> GetRendezVousByPatientAsync(int patientId)
        {
            return await _context.RendezVous
                .Include(r => r.Medecin)
                    .ThenInclude(m => m!.User)
                .Include(r => r.Patient)
                    .ThenInclude(p => p!.User)
                .Where(r => r.PatientID == patientId)
                .OrderBy(r => r.DateRendezVous)
                .ToListAsync();
        }

        public async Task<RendezVous?> GetRendezVousByIdAsync(int id)
        {
            return await _context.RendezVous
                .Include(r => r.Medecin)
                    .ThenInclude(m => m!.User)
                .Include(r => r.Patient)
                    .ThenInclude(p => p!.User)
                .FirstOrDefaultAsync(r => r.RendezVousID == id);
        }

        public async Task<bool> UpdateRendezVousStatutAsync(int rendezVousId, string statut)
        {
            if (string.IsNullOrWhiteSpace(statut))
                throw new ArgumentException("Le statut ne peut pas être null ou vide.", nameof(statut));

            // Valider le statut
            if (!Helpers.RendezVousStatusValidator.IsValidStatus(statut))
            {
                throw new ArgumentException($"Statut invalide : {statut}. Statuts valides : {string.Join(", ", Helpers.RendezVousStatusValidator.GetValidStatuses())}", nameof(statut));
            }

            var rendezVous = await _context.RendezVous.FindAsync(rendezVousId);
            if (rendezVous == null) return false;

            rendezVous.Statut = statut;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

