using Microsoft.AspNetCore.Mvc;
using ResortBase.Services;

namespace ResortBase.Controllers
{
    [Route("accomodations")]
    public class AccomodationController : Controller
    {
        private readonly IAccomodationService _service;

        public AccomodationController(IAccomodationService service) => _service = service;

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var model = await _service.GetDetailsAsync(id);
            if (model == null) return NotFound();
            return View(model);
        }
    }
}