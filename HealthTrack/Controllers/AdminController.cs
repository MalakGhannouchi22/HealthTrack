using Microsoft.AspNetCore.Mvc;
using HealthTrack.Services;
using HealthTrack.Data;
using Microsoft.EntityFrameworkCore;
using HealthTrack.Models;
using System;

namespace HealthTrack.Controllers
{
    public class AdminController : Controller
    {
        private readonly IMedecinService _medecinService;
        private readonly IUserService _userService;
        private readonly IRendezVousService _rendezVousService;
        private readonly ApplicationDbContext _context;

        public AdminController(
            IMedecinService medecinService,
            IUserService userService,
            IRendezVousService rendezVousService,
            ApplicationDbContext context)
        {
            _medecinService = medecinService;
            _userService = userService;
            _rendezVousService = rendezVousService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Vérification de session simple
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");
            
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(userRole))
            {
                TempData["Error"] = "Vous devez être connecté pour accéder à cette page.";
                return RedirectToAction("Login", "Account");
            }
            
            // Comparaison insensible à la casse
            if (!string.Equals(userRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = $"Accès refusé. Cette page est réservée aux administrateurs. (Rôle actuel: {userRole ?? "Aucun"})";
                return RedirectToAction("Login", "Account");
            }

            var medecinsEnAttente = await _medecinService.GetMedecinsEnAttenteAsync();
            var medecinsValides = await _medecinService.GetMedecinsValidesAsync();
            var totalRendezVous = await _context.RendezVous.CountAsync();
            var totalPatients = await _context.Patients.CountAsync();
            var totalMedecins = await _context.Medecins.CountAsync(m => m.Valide);

            ViewBag.MedecinsEnAttente = medecinsEnAttente;
            ViewBag.MedecinsValides = medecinsValides;
            ViewBag.TotalRendezVous = totalRendezVous;
            ViewBag.TotalPatients = totalPatients;
            ViewBag.TotalMedecins = totalMedecins;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ValiderMedecin(int medecinId, bool valide)
        {
            // Vérification de session simple
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");
            
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(userRole))
            {
                TempData["Error"] = "Vous devez être connecté pour accéder à cette page.";
                return RedirectToAction("Login", "Account");
            }
            
            // Comparaison insensible à la casse
            if (!string.Equals(userRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = $"Accès refusé. Cette page est réservée aux administrateurs. (Rôle actuel: {userRole ?? "Aucun"})";
                return RedirectToAction("Login", "Account");
            }

            var result = await _medecinService.UpdateMedecinValidationAsync(medecinId, valide);
            if (result)
            {
                TempData["Success"] = valide ? "Médecin validé avec succès." : "Validation du médecin annulée.";
            }
            else
            {
                TempData["Error"] = "Erreur lors de la validation du médecin.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SupprimerMedecin(int medecinId)
        {
            // Vérification de session simple
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");
            
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(userRole))
            {
                TempData["Error"] = "Vous devez être connecté pour accéder à cette page.";
                return RedirectToAction("Login", "Account");
            }
            
            // Comparaison insensible à la casse
            if (!string.Equals(userRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = $"Accès refusé. Cette page est réservée aux administrateurs. (Rôle actuel: {userRole ?? "Aucun"})";
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // Récupérer le médecin avec son utilisateur
                var medecin = await _context.Medecins
                    .Include(m => m.User)
                    .Include(m => m.RendezVous)
                    .FirstOrDefaultAsync(m => m.MedecinID == medecinId);

                if (medecin == null)
                {
                    TempData["Error"] = "Médecin introuvable.";
                    return RedirectToAction("Index");
                }

                // Supprimer tous les dossiers patients associés au médecin
                var dossiersMedecin = await _context.DossiersPatients
                    .Where(d => d.MedecinID == medecin.MedecinID)
                    .ToListAsync();
                if (dossiersMedecin.Any())
                {
                    _context.DossiersPatients.RemoveRange(dossiersMedecin);
                }

                // Supprimer tous les rendez-vous associés au médecin
                if (medecin.RendezVous.Any())
                {
                    _context.RendezVous.RemoveRange(medecin.RendezVous);
                }

                // Supprimer le médecin
                _context.Medecins.Remove(medecin);

                // Supprimer l'utilisateur associé
                if (medecin.User != null)
                {
                    _context.Users.Remove(medecin.User);
                }

                // Sauvegarder les changements
                await _context.SaveChangesAsync();

                TempData["Success"] = "Médecin et compte utilisateur supprimés avec succès.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Erreur lors de la suppression : {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> ListeUsers()
        {
            // Vérification de session simple
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");
            
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(userRole))
            {
                TempData["Error"] = "Vous devez être connecté pour accéder à cette page.";
                return RedirectToAction("Login", "Account");
            }
            
            // Comparaison insensible à la casse
            if (!string.Equals(userRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = $"Accès refusé. Cette page est réservée aux administrateurs. (Rôle actuel: {userRole ?? "Aucun"})";
                return RedirectToAction("Login", "Account");
            }

            // Récupérer tous les utilisateurs avec leurs mots de passe
            var users = await _context.Users
                .Include(u => u.Medecin)
                .Include(u => u.Patient)
                .OrderBy(u => u.Role)
                .ThenBy(u => u.Nom)
                .ThenBy(u => u.Prenom)
                .ToListAsync();

            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SupprimerUser(int userId)
        {
            // Vérification de session simple
            var currentUserId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");
            
            if (string.IsNullOrEmpty(currentUserId) || string.IsNullOrEmpty(userRole))
            {
                TempData["Error"] = "Vous devez être connecté pour accéder à cette page.";
                return RedirectToAction("Login", "Account");
            }
            
            // Comparaison insensible à la casse
            if (!string.Equals(userRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = $"Accès refusé. Cette page est réservée aux administrateurs. (Rôle actuel: {userRole ?? "Aucun"})";
                return RedirectToAction("Login", "Account");
            }

            // Empêcher la suppression de son propre compte
            if (int.TryParse(currentUserId, out int currentId) && currentId == userId)
            {
                TempData["Error"] = "Vous ne pouvez pas supprimer votre propre compte.";
                return RedirectToAction("ListeUsers");
            }

            try
            {
                // Récupérer l'utilisateur avec toutes ses relations
                var user = await _context.Users
                    .Include(u => u.Medecin)
                    .Include(u => u.Patient)
                    .FirstOrDefaultAsync(u => u.UserID == userId);

                if (user == null)
                {
                    TempData["Error"] = "Utilisateur introuvable.";
                    return RedirectToAction("ListeUsers");
                }

                // Supprimer tous les dossiers patients associés au médecin
                if (user.Medecin != null)
                {
                    var dossiersMedecin = await _context.DossiersPatients
                        .Where(d => d.MedecinID == user.Medecin.MedecinID)
                        .ToListAsync();
                    if (dossiersMedecin.Any())
                    {
                        _context.DossiersPatients.RemoveRange(dossiersMedecin);
                    }
                }

                // Supprimer tous les dossiers patients associés au patient
                if (user.Patient != null)
                {
                    var dossiersPatient = await _context.DossiersPatients
                        .Where(d => d.PatientID == user.Patient.PatientID)
                        .ToListAsync();
                    if (dossiersPatient.Any())
                    {
                        _context.DossiersPatients.RemoveRange(dossiersPatient);
                    }
                }

                // Supprimer tous les rendez-vous associés au médecin
                if (user.Medecin != null)
                {
                    var rendezVousMedecin = await _context.RendezVous
                        .Where(r => r.MedecinID == user.Medecin.MedecinID)
                        .ToListAsync();
                    if (rendezVousMedecin.Any())
                    {
                        _context.RendezVous.RemoveRange(rendezVousMedecin);
                    }
                }

                // Supprimer tous les rendez-vous associés au patient
                if (user.Patient != null)
                {
                    var rendezVousPatient = await _context.RendezVous
                        .Where(r => r.PatientID == user.Patient.PatientID)
                        .ToListAsync();
                    if (rendezVousPatient.Any())
                    {
                        _context.RendezVous.RemoveRange(rendezVousPatient);
                    }
                }

                // Supprimer le médecin si existe
                if (user.Medecin != null)
                {
                    _context.Medecins.Remove(user.Medecin);
                }

                // Supprimer le patient si existe
                if (user.Patient != null)
                {
                    _context.Patients.Remove(user.Patient);
                }

                // Supprimer l'utilisateur
                _context.Users.Remove(user);

                // Sauvegarder les changements
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Utilisateur {user.Prenom} {user.Nom} et toutes ses données associées ont été supprimés avec succès.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Erreur lors de la suppression : {ex.Message}";
            }

            return RedirectToAction("ListeUsers");
        }
    }
}
