using System;
using Microsoft.EntityFrameworkCore;
using HealthTrack.Data;
using HealthTrack.Models;

namespace HealthTrack.Services
{
    public class MedecinService : IMedecinService
    {
        private readonly ApplicationDbContext _context;

        public MedecinService(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<Medecin> CreateMedecinAsync(Medecin medecin)
        {
            if (medecin == null)
                throw new ArgumentNullException(nameof(medecin));

            _context.Medecins.Add(medecin);
            await _context.SaveChangesAsync();
            return medecin;
        }

        public async Task<List<Medecin>> GetMedecinsEnAttenteAsync()
        {
            return await _context.Medecins
                .Include(m => m.User)
                .Where(m => !m.Valide)
                .ToListAsync();
        }

        public async Task<Medecin?> GetMedecinByIdAsync(int id)
        {
            return await _context.Medecins
                .Include(m => m.User)
                .FirstOrDefaultAsync(m => m.MedecinID == id);
        }

        public async Task<bool> UpdateMedecinValidationAsync(int medecinId, bool valide)
        {
            var medecin = await _context.Medecins.FindAsync(medecinId);
            if (medecin == null) return false;

            medecin.Valide = valide;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Medecin>> GetMedecinsValidesAsync()
        {
            return await _context.Medecins
                .Include(m => m.User)
                .Where(m => m.Valide)
                .ToListAsync();
        }
    }
}

