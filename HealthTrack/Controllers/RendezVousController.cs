using Microsoft.AspNetCore.Mvc;
using HealthTrack.Services;
using HealthTrack.Models;
using HealthTrack.Data;
using Microsoft.EntityFrameworkCore;

namespace HealthTrack.Controllers
{
    public class RendezVousController : Controller
    {
        private readonly IRendezVousService _rendezVousService;
        private readonly IMedecinService _medecinService;
        private readonly ApplicationDbContext _context;

        public RendezVousController(
            IRendezVousService rendezVousService,
            IMedecinService medecinService,
            ApplicationDbContext context)
        {
            _rendezVousService = rendezVousService;
            _medecinService = medecinService;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var medecinsValides = await _medecinService.GetMedecinsValidesAsync();
            ViewBag.Medecins = medecinsValides;
            
            // Récupérer toutes les spécialités uniques
            var specialites = await _context.Medecins
                .Where(m => m.Valide)
                .Select(m => m.Specialite)
                .Distinct()
                .OrderBy(s => s)
                .ToListAsync();
            ViewBag.Specialites = specialites;
            
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int medecinId, DateTime dateRendezVous)
        {
            // Validation de la date
            if (dateRendezVous < DateTime.Now)
            {
                TempData["Error"] = "La date du rendez-vous ne peut pas être dans le passé.";
                var medecinsValides = await _medecinService.GetMedecinsValidesAsync();
                ViewBag.Medecins = medecinsValides;
                return View();
            }

            // Validation des heures de travail (08h00 à 16h00)
            if (dateRendezVous.Hour < 8 || dateRendezVous.Hour >= 16)
            {
                TempData["Error"] = "Les rendez-vous sont disponibles uniquement entre 08h00 et 16h00.";
                var medecinsValides = await _medecinService.GetMedecinsValidesAsync();
                ViewBag.Medecins = medecinsValides;
                return View();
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
                TempData["Error"] = "Vous devez être connecté en tant que patient pour prendre un rendez-vous.";
                return RedirectToAction("Login", "Account");
            }

            var medecin = await _medecinService.GetMedecinByIdAsync(medecinId);
            if (medecin == null || !medecin.Valide)
            {
                TempData["Error"] = "Médecin invalide ou non validé.";
                var medecinsValides = await _medecinService.GetMedecinsValidesAsync();
                ViewBag.Medecins = medecinsValides;
                return View();
            }

            // VÉRIFICATION ATOMIQUE : Utiliser une transaction pour éviter les doubles réservations
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Vérifier de manière atomique si le créneau est disponible
                var hasConflict = await _context.RendezVous
                    .AnyAsync(r => r.MedecinID == medecinId &&
                                 r.DateRendezVous.Date == dateRendezVous.Date &&
                                 r.DateRendezVous.Hour == dateRendezVous.Hour &&
                                 r.Statut != "Annulé");

                if (hasConflict)
                {
                    await transaction.RollbackAsync();
                    TempData["Error"] = "Ce créneau a déjà été réservé par un autre patient. Veuillez choisir une autre heure.";
                    var medecinsValides = await _medecinService.GetMedecinsValidesAsync();
                    ViewBag.Medecins = medecinsValides;
                    return View();
                }

                var rendezVous = new RendezVous
                {
                    MedecinID = medecinId,
                    PatientID = user.Patient.PatientID,
                    DateRendezVous = dateRendezVous,
                    Statut = "En attente"
                };

                _context.RendezVous.Add(rendezVous);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Success"] = "Rendez-vous créé avec succès !";
                return RedirectToAction("Dashboard", "Patients");
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "Une erreur est survenue lors de la création du rendez-vous. Veuillez réessayer.";
                var medecinsValides = await _medecinService.GetMedecinsValidesAsync();
                ViewBag.Medecins = medecinsValides;
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> ListeMedecins()
        {
            var medecinsValides = await _medecinService.GetMedecinsValidesAsync();
            return View(medecinsValides);
        }

        [HttpGet]
        public async Task<IActionResult> GetAvailableSlots(int medecinId, int year, int month)
        {
            if (medecinId <= 0)
            {
                return BadRequest(new { error = "Médecin invalide" });
            }

            // Récupérer tous les rendez-vous du médecin pour le mois
            var rendezVous = await _rendezVousService.GetRendezVousByMedecinAsync(medecinId);
            
            // Filtrer les rendez-vous du mois et non annulés
            var rendezVousMois = rendezVous
                .Where(r => r.DateRendezVous.Year == year && 
                           r.DateRendezVous.Month == month &&
                           r.Statut != "Annulé" &&
                           r.DateRendezVous >= DateTime.Now)
                .ToList();

            // Créer un dictionnaire pour stocker les heures occupées par jour
            var occupiedSlots = new Dictionary<string, List<int>>();
            
            foreach (var rv in rendezVousMois)
            {
                var dateKey = rv.DateRendezVous.ToString("yyyy-MM-dd");
                var hour = rv.DateRendezVous.Hour;
                
                if (!occupiedSlots.ContainsKey(dateKey))
                {
                    occupiedSlots[dateKey] = new List<int>();
                }
                
                if (!occupiedSlots[dateKey].Contains(hour))
                {
                    occupiedSlots[dateKey].Add(hour);
                }
            }

            // Générer les créneaux disponibles pour chaque jour du mois
            var calendarData = new Dictionary<string, object>();
            var daysInMonth = DateTime.DaysInMonth(year, month);
            var startHour = 8; // 08h00
            var endHour = 16; // 16h00

            for (int day = 1; day <= daysInMonth; day++)
            {
                var date = new DateTime(year, month, day);
                var dateKey = date.ToString("yyyy-MM-dd");
                
                // Ignorer les dates passées
                if (date.Date < DateTime.Now.Date)
                {
                    continue;
                }

                var occupiedHours = occupiedSlots.ContainsKey(dateKey) 
                    ? occupiedSlots[dateKey] 
                    : new List<int>();

                var availableHours = new List<int>();
                for (int hour = startHour; hour < endHour; hour++)
                {
                    if (!occupiedHours.Contains(hour))
                    {
                        availableHours.Add(hour);
                    }
                }

                calendarData[dateKey] = new
                {
                    date = dateKey,
                    day = day,
                    dayOfWeek = date.DayOfWeek.ToString(),
                    available = availableHours,
                    reserved = occupiedHours,
                    isFullyBooked = availableHours.Count == 0,
                    isPast = date.Date < DateTime.Now.Date
                };
            }

            return Json(calendarData);
        }
    }
}
