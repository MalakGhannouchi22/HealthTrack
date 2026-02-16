using System.Net.Http;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using HealthTrack.Models;
using HealthTrack.Services;
using HealthTrack.Data;
using Microsoft.EntityFrameworkCore;

namespace HealthTrack.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        private readonly IMedecinService _medecinService;
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AccountController(
            IUserService userService,
            IMedecinService medecinService,
            ApplicationDbContext context,
            IWebHostEnvironment webHostEnvironment)
        {
            _userService = userService;
            _medecinService = medecinService;
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Veuillez remplir tous les champs.";
                return View();
            }

            // Authentifier l'utilisateur (vérifie aussi l'existence)
            var authenticatedUser = await _userService.AuthenticateAsync(email, password);
            if (authenticatedUser == null)
            {
                ViewBag.Error = "Email ou mot de passe incorrect.";
                return View();
            }

            // Stocker les informations de l'utilisateur en session
            HttpContext.Session.SetString("UserId", authenticatedUser.UserID.ToString());
            HttpContext.Session.SetString("UserEmail", authenticatedUser.Email);
            HttpContext.Session.SetString("UserRole", authenticatedUser.Role ?? "");
            HttpContext.Session.SetString("UserName", $"{authenticatedUser.Prenom} {authenticatedUser.Nom}");

            // Vérifier que la session est bien sauvegardée
            var savedRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(savedRole))
            {
                ViewBag.Error = "Erreur lors de la création de la session. Veuillez réessayer.";
                return View();
            }

            // Redirection selon le rôle (comparaison insensible à la casse)
            var role = authenticatedUser.Role?.Trim();
            if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Index", "Admin");
            }
            else if (string.Equals(role, "Medecin", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Dashboard", "Medecins");
            }
            else if (string.Equals(role, "Patient", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Dashboard", "Patients");
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignUp(
            string role,
            string nom,
            string prenom,
            string email,
            string numTel,
            string motDePasse,
            string? specialite,
            string? cin,
            IFormFile? attestation,
            string? latitude,
            string? longitude)
        {
            // Validation des rôles autorisés
            var validRoles = new[] { "Admin", "Medecin", "Patient" };
            if (string.IsNullOrEmpty(role) || !validRoles.Contains(role))
            {
                ViewBag.Error = "Rôle invalide. Rôles autorisés : Admin, Medecin, Patient.";
                return View();
            }

            if (string.IsNullOrEmpty(nom) || string.IsNullOrEmpty(prenom) || 
                string.IsNullOrEmpty(email) || string.IsNullOrEmpty(motDePasse))
            {
                ViewBag.Error = "Veuillez remplir tous les champs obligatoires.";
                return View();
            }

            // Vérifier si l'email existe déjà
            if (await _userService.UserExistsAsync(email))
            {
                ViewBag.Error = "Cet email est déjà utilisé.";
                return View();
            }

            // Créer l'utilisateur (mot de passe en clair)
            var user = new User
            {
                Role = role,
                Nom = nom,
                Prenom = prenom,
                Email = email,
                Num_Tel = numTel,
                MotDePasse = motDePasse // Stockage en clair
            };

            await _userService.CreateUserAsync(user);

            // Si c'est un médecin, créer le profil médecin
            if (role == "Medecin")
            {
                if (string.IsNullOrEmpty(specialite) || string.IsNullOrEmpty(cin))
                {
                    ViewBag.Error = "Pour un compte médecin, la spécialité et le CIN sont obligatoires.";
                    _context.Users.Remove(user);
                    await _context.SaveChangesAsync();
                    return View();
                }

                // Vérifier si le CIN existe déjà
                var cinExists = await _context.Medecins.AnyAsync(m => m.CIN == cin);
                if (cinExists)
                {
                    ViewBag.Error = "Ce numéro de CIN est déjà utilisé par un autre médecin.";
                    _context.Users.Remove(user);
                    await _context.SaveChangesAsync();
                    return View();
                }

                string? attestationPath = null;
                if (attestation != null && attestation.Length > 0)
                {
                    // Validation inline du fichier uploadé
                    var allowedImageTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/gif" };
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    const long maxFileSize = 5 * 1024 * 1024; // 5 MB

                    if (attestation.Length > maxFileSize)
                    {
                        ViewBag.Error = "Le fichier est trop volumineux. Taille maximale : 5 MB.";
                        _context.Users.Remove(user);
                        await _context.SaveChangesAsync();
                        return View();
                    }

                    if (!allowedImageTypes.Contains(attestation.ContentType.ToLower()))
                    {
                        ViewBag.Error = "Type de fichier non autorisé. Types autorisés : JPG, PNG, GIF.";
                        _context.Users.Remove(user);
                        await _context.SaveChangesAsync();
                        return View();
                    }

                    var extension = Path.GetExtension(attestation.FileName).ToLower();
                    if (!allowedExtensions.Contains(extension))
                    {
                        ViewBag.Error = "Extension de fichier non autorisée. Extensions autorisées : .jpg, .jpeg, .png, .gif.";
                        _context.Users.Remove(user);
                        await _context.SaveChangesAsync();
                        return View();
                    }

                    if (attestation.FileName.Contains("..") || attestation.FileName.Contains("/") || attestation.FileName.Contains("\\"))
                    {
                        ViewBag.Error = "Le nom du fichier contient des caractères non autorisés.";
                        _context.Users.Remove(user);
                        await _context.SaveChangesAsync();
                        return View();
                    }

                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "attestations");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    // Générer un nom de fichier unique
                    var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(attestation.FileName)}";
                    uniqueFileName = string.Join("_", uniqueFileName.Split(Path.GetInvalidFileNameChars()));
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await attestation.CopyToAsync(fileStream);
                    }
                    attestationPath = $"/uploads/attestations/{uniqueFileName}";
                }

                try
                {
                    // Parser les coordonnées géographiques
                    double? lat = null;
                    double? lng = null;
                    if (!string.IsNullOrEmpty(latitude) && double.TryParse(latitude, out double latValue))
                    {
                        lat = latValue;
                    }
                    if (!string.IsNullOrEmpty(longitude) && double.TryParse(longitude, out double lngValue))
                    {
                        lng = lngValue;
                    }

                    var medecin = new Medecin
                    {
                        UserID = user.UserID,
                        Specialite = specialite,
                        CIN = cin,
                        Attestation = attestationPath,
                        Valide = false, // Doit être validé par l'admin
                        Latitude = lat,
                        Longitude = lng
                    };

                    await _medecinService.CreateMedecinAsync(medecin);
                }
                catch (Microsoft.EntityFrameworkCore.DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException sqlEx && sqlEx.Number == 2601)
                {
                    // Erreur de clé unique (CIN dupliqué)
                    ViewBag.Error = "Ce numéro de CIN est déjà utilisé par un autre médecin. Veuillez utiliser un autre CIN.";
                    _context.Users.Remove(user);
                    await _context.SaveChangesAsync();
                    return View();
                }
                catch (Exception)
                {
                    ViewBag.Error = "Une erreur est survenue lors de la création du profil médecin. Veuillez réessayer.";
                    _context.Users.Remove(user);
                    await _context.SaveChangesAsync();
                    return View();
                }
            }
            // Si c'est un patient, créer le profil patient
            else if (role == "Patient")
            {
                var patient = new Patient
                {
                    UserID = user.UserID
                };
                _context.Patients.Add(patient);
                await _context.SaveChangesAsync();
            }

            TempData["Success"] = "Inscription réussie ! Vous pouvez maintenant vous connecter.";
            return RedirectToAction("Login");
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                TempData["Error"] = "Vous devez être connecté pour accéder à votre profil.";
                return RedirectToAction("Login");
            }

            var user = await _context.Users
                .Include(u => u.Medecin)
                .Include(u => u.Patient)
                .FirstOrDefaultAsync(u => u.UserID == userId);

            if (user == null)
            {
                TempData["Error"] = "Utilisateur introuvable.";
                return RedirectToAction("Login");
            }

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(string nom, string prenom, string email, string? numTel, string? motDePasse, string? latitude, string? longitude)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                TempData["Error"] = "Vous devez être connecté pour modifier votre profil.";
                return RedirectToAction("Login");
            }

            var user = await _context.Users
                .Include(u => u.Medecin)
                .Include(u => u.Patient)
                .FirstOrDefaultAsync(u => u.UserID == userId);

            if (user == null)
            {
                TempData["Error"] = "Utilisateur introuvable.";
                return RedirectToAction("Profile");
            }

            // Validation des champs obligatoires
            if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(prenom) || string.IsNullOrWhiteSpace(email))
            {
                TempData["Error"] = "Le nom, le prénom et l'email sont obligatoires.";
                return RedirectToAction("Profile");
            }

            // Vérifier si l'email existe déjà pour un autre utilisateur
            if (email.Trim() != user.Email)
            {
                var emailExists = await _context.Users.AnyAsync(u => u.Email == email.Trim() && u.UserID != userId);
                if (emailExists)
                {
                    TempData["Error"] = "Cet email est déjà utilisé par un autre utilisateur.";
                    return RedirectToAction("Profile");
                }
            }

            // Mettre à jour les informations (toujours mettre à jour même si identiques pour forcer le suivi EF)
            var trimmedNom = nom.Trim();
            var trimmedPrenom = prenom.Trim();
            var trimmedEmail = email.Trim();
            
            user.Nom = trimmedNom;
            user.Prenom = trimmedPrenom;
            user.Email = trimmedEmail;
            
            if (!string.IsNullOrWhiteSpace(numTel))
                user.Num_Tel = numTel.Trim();
            else
                user.Num_Tel = null;
                
            if (!string.IsNullOrWhiteSpace(motDePasse))
                user.MotDePasse = motDePasse;

            // Marquer explicitement l'entité comme modifiée pour forcer la mise à jour
            _context.Users.Update(user);

            // Mettre à jour le nom dans la session
            HttpContext.Session.SetString("UserName", $"{trimmedPrenom} {trimmedNom}");
            HttpContext.Session.SetString("UserEmail", trimmedEmail);

            // Mettre à jour les coordonnées géographiques si c'est un médecin
            if (user.Role == "Medecin" && user.Medecin != null && !string.IsNullOrEmpty(latitude) && !string.IsNullOrEmpty(longitude))
            {
                if (double.TryParse(latitude, out double latValue) && double.TryParse(longitude, out double lngValue))
                {
                    user.Medecin.Latitude = latValue;
                    user.Medecin.Longitude = lngValue;
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Profil mis à jour avec succès.";
            return RedirectToAction("Profile");
        }
    }
}

