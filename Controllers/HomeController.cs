using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ResortBase.Models;
using ResortBase.Services;
using ResortBase.Models.View;

namespace ResortBase.Controllers
{
    public class HomeController : Controller
    {
        private readonly IAccomodationService _accomodations;
        private readonly IReviewService _reviews;

        public HomeController(IAccomodationService accomodations, IReviewService reviews)
        {
            _accomodations = accomodations;
            _reviews = reviews;
        }

        [HttpGet]
        [Route("/")]
        public async Task<IActionResult> Index()
        {
            var model = new HomeViewModel
            {
                Accomodations = await _accomodations.GetCardsAsync(),
                Reviews = await _reviews.GetLatestAsync(3)
            };
            return View(model);
        }

        [HttpGet]
        [Route("/privacy")]
        public async Task<IActionResult> Privacy()
        {
            return View();
        }

        [HttpGet]
        [Route("/error")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}