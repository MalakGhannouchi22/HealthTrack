using HealthTrack.Data;
using HealthTrack.Models;
using HealthTrack.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HealthTrack.Controllers
{
    public class MedecinsController : Controller
    {
        private readonly IRendezVousService _rendezVousService;
        private readonly IMedecinService _medecinService;
        private readonly ApplicationDbContext _context;
        private readonly IPdfService _pdfService;

        public MedecinsController(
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
            if (string.IsNullOrEmpty(userRole) || !string.Equals(userRole, "Medecin", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Login", "Account");
            }

            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _context.Users
                .Include(u => u.Medecin)
                .FirstOrDefaultAsync(u => u.UserID == userId);

            if (user?.Medecin == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var maintenant = DateTime.Now;
            var rendezVous = await _rendezVousService.GetRendezVousByMedecinAsync(user.Medecin.MedecinID);
            
            // Filtrer en mémoire (les données sont déjà chargées avec les relations nécessaires)
            var rendezVousAVenir = rendezVous
                .Where(r => r.DateRendezVous >= maintenant && r.Statut != "Annulé" && r.Statut != "Terminé")
                .OrderBy(r => r.DateRendezVous)
                .ToList();
            
            var rendezVousPasses = rendezVous
                .Where(r => r.DateRendezVous < maintenant || r.Statut == "Annulé")
                .OrderByDescending(r => r.DateRendezVous)
                .ToList();
            
            // Compter les rendez-vous terminés (tous les rendez-vous avec statut "Terminé", peu importe la date)
            var rendezVousTermines = rendezVous
                .Where(r => r.Statut == "Terminé")
                .OrderByDescending(r => r.DateRendezVous)
                .ToList();
            
            var rendezVousAnnules = rendezVous
                .Where(r => r.Statut == "Annulé")
                .ToList();

            // Récupérer les dossiers associés aux rendez-vous terminés
            var dossiers = await _context.DossiersPatients
                .Include(d => d.Patient)
                    .ThenInclude(p => p.User)
                .Where(d => d.MedecinID == user.Medecin.MedecinID)
                .OrderByDescending(d => d.DateConsultation)
                .Take(5)
                .ToListAsync();

            ViewBag.RendezVousAVenir = rendezVousAVenir;
            ViewBag.RendezVousPasses = rendezVousPasses;
            ViewBag.RendezVousTermines = rendezVousTermines;
            ViewBag.RendezVousAnnules = rendezVousAnnules;
            ViewBag.DossiersRecents = dossiers;
            ViewBag.Medecin = user.Medecin;
            ViewBag.User = user;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatutRendezVous(int rendezVousId, string statut)
        {
            // Vérification de session simple
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || !string.Equals(userRole, "Medecin", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Login", "Account");
            }

            var result = await _rendezVousService.UpdateRendezVousStatutAsync(rendezVousId, statut);
            if (result)
            {
                TempData["Success"] = "Statut du rendez-vous mis à jour.";
                
                // Si le statut est "Confirmé", rediriger vers la page de création de dossier
                if (statut == "Confirmé")
                {
                    return RedirectToAction("CreerDossier", new { rendezVousId = rendezVousId });
                }
            }
            else
            {
                TempData["Error"] = "Erreur lors de la mise à jour du rendez-vous.";
            }

            return RedirectToAction("Dashboard");
        }

        [HttpGet]
        public async Task<IActionResult> CreerDossier(int rendezVousId)
        {
            // Vérification de session
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || !string.Equals(userRole, "Medecin", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Login", "Account");
            }

            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _context.Users
                .Include(u => u.Medecin)
                .FirstOrDefaultAsync(u => u.UserID == userId);

            if (user?.Medecin == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Récupérer le rendez-vous avec les informations du patient
            var rendezVous = await _context.RendezVous
                .Include(r => r.Patient)
                .ThenInclude(p => p.User)
                .FirstOrDefaultAsync(r => r.RendezVousID == rendezVousId && r.MedecinID == user.Medecin.MedecinID);

            if (rendezVous == null)
            {
                TempData["Error"] = "Rendez-vous introuvable.";
                return RedirectToAction("Dashboard");
            }

            ViewBag.RendezVous = rendezVous;
            ViewBag.Patient = rendezVous.Patient;
            ViewBag.Medecin = user.Medecin;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreerDossier(
            int rendezVousId,
            string nomComplet,
            string? numeroDossier,
            int age,
            string sexe,
            DateTime dateConsultation,
            decimal taille,
            decimal poids,
            decimal? imc,
            string tensionArterielle,
            int frequenceCardiaque,
            decimal temperature,
            decimal? hba1c,
            decimal? cholesterol,
            string allergies,
            string? diagnostic,
            string? traitement,
            string? notes)
        {
            // Vérification de session
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || !string.Equals(userRole, "Medecin", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Login", "Account");
            }

            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _context.Users
                .Include(u => u.Medecin)
                .FirstOrDefaultAsync(u => u.UserID == userId);

            if (user?.Medecin == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Vérifier que le rendez-vous appartient au médecin
            var rendezVous = await _context.RendezVous
                .Include(r => r.Patient)
                    .ThenInclude(p => p.User)
                .FirstOrDefaultAsync(r => r.RendezVousID == rendezVousId && r.MedecinID == user.Medecin.MedecinID);

            if (rendezVous == null)
            {
                TempData["Error"] = "Rendez-vous introuvable.";
                return RedirectToAction("Dashboard");
            }

            // Générer le numéro de dossier automatiquement au format A001, A002, etc.
            if (string.IsNullOrWhiteSpace(numeroDossier))
            {
                // Récupérer le dernier numéro de dossier
                var dernierDossier = await _context.DossiersPatients
                    .Where(d => d.NumeroDossier != null && d.NumeroDossier.StartsWith("A"))
                    .OrderByDescending(d => d.NumeroDossier)
                    .FirstOrDefaultAsync();

                int prochainNumero = 1;
                if (dernierDossier != null && !string.IsNullOrEmpty(dernierDossier.NumeroDossier) && dernierDossier.NumeroDossier.Length > 1)
                {
                    // Extraire le numéro du dernier dossier (ex: A001 -> 1)
                    var numeroStr = dernierDossier.NumeroDossier.Substring(1);
                    if (int.TryParse(numeroStr, out int dernierNumero))
                    {
                        prochainNumero = dernierNumero + 1;
                    }
                }

                // Formater avec 3 chiffres : A001, A002, etc.
                numeroDossier = $"A{prochainNumero:D3}";
            }

            // Créer le dossier patient
            var dossier = new DossierPatient
            {
                RendezVousID = rendezVousId,
                MedecinID = user.Medecin.MedecinID,
                PatientID = rendezVous.PatientID,
                NomComplet = nomComplet,
                NumeroDossier = numeroDossier,
                Age = age,
                Sexe = sexe,
                DateConsultation = dateConsultation,
                Taille = taille,
                Poids = poids,
                IMC = imc,
                TensionArterielle = tensionArterielle,
                FrequenceCardiaque = frequenceCardiaque,
                Temperature = temperature,
                HbA1c = hba1c,
                Cholesterol = cholesterol,
                Allergies = allergies,
                Diagnostic = diagnostic,
                Traitement = traitement,
                Notes = notes,
                DateAjout = DateTime.UtcNow
            };

            _context.DossiersPatients.Add(dossier);
            
            // Marquer le rendez-vous comme "Terminé"
            rendezVous.Statut = "Terminé";
            _context.RendezVous.Update(rendezVous);
            
            await _context.SaveChangesAsync();

            // Générer le PDF du dossier
            var pdfBytes = _pdfService.GenerateDossierPatientPdf(
                dossier, 
                user.Medecin, 
                rendezVous.Patient, 
                user, 
                rendezVous.Patient.User
            );

            // Sauvegarder le PDF dans la session pour le téléchargement
            HttpContext.Session.SetString($"DossierPdf_{dossier.DossierID}", Convert.ToBase64String(pdfBytes));

            TempData["Success"] = "Dossier patient créé avec succès ! Le PDF est disponible en téléchargement.";
            TempData["DossierId"] = dossier.DossierID;
            return RedirectToAction("Dashboard");
        }

        [HttpGet]
        public async Task<IActionResult> TelechargerPdf(int dossierId)
        {
            // Vérification de session
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || !string.Equals(userRole, "Medecin", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Login", "Account");
            }

            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _context.Users
                .Include(u => u.Medecin)
                .FirstOrDefaultAsync(u => u.UserID == userId);

            if (user?.Medecin == null)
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
                .FirstOrDefaultAsync(d => d.DossierID == dossierId && d.MedecinID == user.Medecin.MedecinID);

            if (dossier == null)
            {
                TempData["Error"] = "Dossier introuvable.";
                return RedirectToAction("Dashboard");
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

        [HttpGet]
        public async Task<IActionResult> Visites()
        {
            // Vérification de session
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || !string.Equals(userRole, "Medecin", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Login", "Account");
            }

            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _context.Users
                .Include(u => u.Medecin)
                .FirstOrDefaultAsync(u => u.UserID == userId);

            if (user?.Medecin == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Récupérer tous les dossiers du médecin
            var dossiers = await _context.DossiersPatients
                .Include(d => d.Patient)
                    .ThenInclude(p => p.User)
                .Include(d => d.RendezVous)
                .Where(d => d.MedecinID == user.Medecin.MedecinID)
                .OrderByDescending(d => d.DateConsultation)
                .ToListAsync();

            ViewBag.Dossiers = dossiers;
            ViewBag.Medecin = user.Medecin;
            ViewBag.User = user;

            return View();
        }
    }private async Task<(double lat, double lon)?> GetCoordinatesAsync(string adresse, string ville)
{
    using var client = new HttpClient();
    client.DefaultRequestHeaders.Add("User-Agent", "HealthTrack");

    string query = $"{adresse}, {ville}, Tunisia";
    string url = $"https://nominatim.openstreetmap.org/search?format=json&q={Uri.EscapeDataString(query)}";

    var response = await client.GetStringAsync(url);
    var json = JsonDocument.Parse(response);

    if (json.RootElement.GetArrayLength() == 0)
        return null;

    var r = json.RootElement[0];
    return (
        double.Parse(r.GetProperty("lat").GetString()),
        double.Parse(r.GetProperty("lon").GetString())
    );
}

    }
