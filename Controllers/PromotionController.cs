using Microsoft.AspNetCore.Mvc;
using ResortBase.Services;

namespace ResortBase.Controllers
{
    [Route("promotions")]
    public class PromotionController : Controller
    {
        private readonly IPromotionService _service;

        public PromotionController(IPromotionService service) => _service = service;

        [HttpGet]
        [Route("")]
        public async Task<IActionResult> Index()
        {
            return View(await _service.GetAllAsync());
        }
    }
}