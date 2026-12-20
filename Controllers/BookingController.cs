using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResortBase.Extensions;
using ResortBase.Services;
using ResortBase.Models.View;

namespace ResortBase.Controllers
{
    [Route("booking")]
    public class BookingController : Controller
    {
        private readonly IBookingService _service;

        public BookingController(IBookingService service) => _service = service;

        [Authorize]
        [HttpGet]
        [Route("")]
        public async Task<IActionResult> Index(int? accomodationId)
        {
            return View(await _service.GetFormAsync(accomodationId));
        }

        [Authorize]
        [HttpPost]
        [Route("")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingFormViewModel form)
        {
            if (ModelState.IsValid)
            {
                var error = await _service.CreateAsync(User.GetUserId(), form);
                if (error == null)
                {
                    TempData["HistoryOk"] = "Бронирование создано.";
                    return RedirectToAction("History", "Profile");
                }
                ModelState.AddModelError("", error);
            }

            await _service.FillOptionsAsync(form);
            return View(nameof(Index), form);
        }

        [HttpGet("busy")]
        public async Task<IActionResult> Busy(int accomodationId)
        {
            return Json(await _service.GetBusyDatesAsync(accomodationId));
        }
    }
}