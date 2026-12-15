using Location_Voiture.Models;
using Location_Voiture.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Location_Voiture.Controllers
{
    public class HomeController : Controller
    {
        private readonly IVoitureRepository _voitureRepository;

        // Injection de dépendances
        public HomeController(IVoitureRepository voitureRepository)
        {
            _voitureRepository = voitureRepository;
        }

        // Page d'accueil dynamique
        public IActionResult Index()
        {
            var voitures = _voitureRepository.GetAll();

            return View(voitures);
        }

        // Page de confidentialité
        public IActionResult Privacy()
        {
            return View();
        }

        // Gestion des erreurs
        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                            ?? HttpContext.TraceIdentifier
            });
        }
    }
}