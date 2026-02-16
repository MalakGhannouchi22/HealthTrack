using System;
using Microsoft.EntityFrameworkCore;
using HealthTrack.Data;
using HealthTrack.Models;

namespace HealthTrack.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<User?> AuthenticateAsync(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("L'email ne peut pas être null ou vide.", nameof(email));

            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Le mot de passe ne peut pas être null ou vide.", nameof(password));

            var user = await _context.Users
                .Include(u => u.Medecin)
                .Include(u => u.Patient)
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
                return null;

            // Comparaison simple en clair
            if (user.MotDePasse == password)
            {
                return user;
            }

            return null;
        }

        public async Task<User> CreateUserAsync(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            // Stockage du mot de passe en clair (pas de hachage)
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> UserExistsAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("L'email ne peut pas être null ou vide.", nameof(email));

            return await _context.Users.AnyAsync(u => u.Email == email);
        }
    }
}
