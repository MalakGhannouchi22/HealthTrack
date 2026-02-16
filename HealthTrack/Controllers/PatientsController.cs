using Microsoft.AspNetCore.Mvc;
using HealthTrack.Services;
using HealthTrack.Models;
using HealthTrack.Data;
using Microsoft.EntityFrameworkCore;

namespace HealthTrack.Controllers
{
    public class PatientsController : Controller
    {
        private readonly IRendezVousService _rendezVousService;
        private readonly IMedecinService _medecinService;
        private readonly ApplicationDbContext _context;
        private readonly IPdfService _pdfService;

        public PatientsController(
            IRendezVousService rendezVousService,
            IMedecinService medecinService,
            ApplicationDbContext context,
            IPdfService pdfService)
        {
            _rendezVousService = rendezVousService;
            _medecinService = medecinService;
            _context = context;
            _pdfService = pdfService;
        }

        public async Task<IActionResult> Dashboard()
        {
            // Vérification de session simple
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || !string.Equals(userRole, "Patient", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Login", "Account");
            }

            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _context.Users
                .Include(u => u.Patient)
                .FirstOrDefaultAsync(u => u.UserID == userId);

            if (user?.Patient == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var maintenant = DateTime.Now;
            var rendezVous = await _rendezVousService.GetRendezVousByPatientAsync(user.Patient.PatientID);
            
            // Filtrer en mémoire (les données sont déjà chargées avec les relations nécessaires)
            var rendezVousPlanifies = rendezVous
                .Where(r => r.DateRendezVous >= maintenant && r.Statut != "Annulé")
                .OrderBy(r => r.DateRendezVous)
                .ToList();
            
            var rendezVousPasses = rendezVous
                .Where(r => r.DateRendezVous < maintenant || r.Statut == "Annulé")
                .OrderByDescending(r => r.DateRendezVous)
                .ToList();

            ViewBag.RendezVousPlanifies = rendezVousPlanifies;
            ViewBag.RendezVousPasses = rendezVousPasses;
            ViewBag.Patient = user.Patient;
            ViewBag.User = user;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AnnulerRendezVous(int rendezVousId)
        {
            // Vérification de session simple
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || !string.Equals(userRole, "Patient", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Login", "Account");
            }

            var rendezVous = await _rendezVousService.GetRendezVousByIdAsync(rendezVousId);
            if (rendezVous == null)
            {
                TempData["Error"] = "Rendez-vous introuvable.";
                return RedirectToAction("Dashboard");
            }

            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _context.Users
                .Include(u => u.Patient)
                .FirstOrDefaultAsync(u => u.UserID == userId);

            if (user?.Patient == null || rendezVous.PatientID != user.Patient.PatientID)
            {
                TempData["Error"] = "Vous n'êtes pas autorisé à annuler ce rendez-vous.";
                return RedirectToAction("Dashboard");
            }

            var result = await _rendezVousService.UpdateRendezVousStatutAsync(rendezVousId, "Annulé");
            if (result)
            {
                TempData["Success"] = "Rendez-vous annulé avec succès.";
            }
            else
            {
                TempData["Error"] = "Erreur lors de l'annulation du rendez-vous.";
            }

            return RedirectToAction("Dashboard");
        }

        [HttpGet]
        public async Task<IActionResult> Rapports()
        {
            // Vérification de session
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || !string.Equals(userRole, "Patient", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Login", "Account");
            }

            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _context.Users
                .Include(u => u.Patient)
                .FirstOrDefaultAsync(u => u.UserID == userId);

            if (user?.Patient == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Récupérer tous les dossiers du patient
            var dossiers = await _context.DossiersPatients
                .Include(d => d.Medecin)
                    .ThenInclude(m => m.User)
                .Include(d => d.RendezVous)
                .Where(d => d.PatientID == user.Patient.PatientID)
                .OrderByDescending(d => d.DateConsultation)
                .ToListAsync();

            ViewBag.Dossiers = dossiers;
            ViewBag.Patient = user.Patient;
            ViewBag.User = user;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> TelechargerRapport(int dossierId)
        {
            // Vérification de session
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || !string.Equals(userRole, "Patient", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Login", "Account");
            }

            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _context.Users
                .Include(u => u.Patient)
                .FirstOrDefaultAsync(u => u.UserID == userId);

            if (user?.Patient == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Récupérer le dossier avec toutes les informations nécessaires
            var dossier = await _context.DossiersPatients
                .Include(d => d.Medecin)
                    .ThenInclude(m => m.User)
                .Include(d => d.Patient)
                    .ThenInclude(p => p.User)
                .Include(d => d.RendezVous)
                .FirstOrDefaultAsync(d => d.DossierID == dossierId && d.PatientID == user.Patient.PatientID);

            if (dossier == null)
            {
                TempData["Error"] = "Rapport introuvable.";
                return RedirectToAction("Rapports");
            }

            // Générer le PDF
            var pdfBytes = _pdfService.GenerateDossierPatientPdf(
                dossier,
                dossier.Medecin,
                dossier.Patient,
                dossier.Medecin.User,
                dossier.Patient.User
            );

            // Nom du fichier : NomPatient_DateConsultation.pdf
            var nomPatient = $"{dossier.Patient.User.Prenom}_{dossier.Patient.User.Nom}";
            // Remplacer les caractères spéciaux pour un nom de fichier valide
            nomPatient = System.Text.RegularExpressions.Regex.Replace(nomPatient, @"[^\w\s-]", "");
            nomPatient = nomPatient.Replace(" ", "_");
            var fileName = $"{nomPatient}_{dossier.DateConsultation:yyyyMMdd}.pdf";
            
            return File(pdfBytes, "application/pdf", fileName);
        }
    }
}
