using HealthTrack.Services;
using Microsoft.AspNetCore.Mvc;

namespace HealthTrack.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMedecinService _medecinService;

        public HomeController(IMedecinService medecinService)
        {
            _medecinService = medecinService;
        }

        public async Task<IActionResult> Index()
        {
            var medecinsValides = await _medecinService.GetMedecinsValidesAsync();
            ViewBag.Medecins = medecinsValides.Take(6).ToList(); // Afficher les 6 premiers médecins
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
