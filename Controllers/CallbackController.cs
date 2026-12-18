using Microsoft.AspNetCore.Mvc;
using ResortBase.Services;
using ResortBase.Models.View;

namespace ResortBase.Controllers
{
    [Route("callback")]
    public class CallbackController : Controller
    {
        private readonly ICallbackService _service;

        public CallbackController(ICallbackService service) => _service = service;

        [HttpPost]
        [Route("")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CallbackFormViewModel form)
        {
            if (!ModelState.IsValid)
            {
                TempData["CallbackError"] = ModelState.Values.SelectMany(v => v.Errors).First().ErrorMessage;
                TempData["CallbackForm"] = System.Text.Json.JsonSerializer.Serialize(form);
            }
            else
            {
                await _service.CreateAsync(form);
                TempData["CallbackOk"] = "Спасибо! Мы скоро свяжемся с вами.";
            }
            return RedirectToAction("Index", "Home", null, "contacts");
        }
    }
}