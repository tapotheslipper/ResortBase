using Microsoft.AspNetCore.Mvc;
using ResortBase.Services;
using ResortBase.Models.View;

namespace ResortBase.Controllers
{
    [Route("subscribe")]
    public class SubscriberController : Controller
    {
        private readonly ISubscriberService _service;

        public SubscriberController(ISubscriberService service) => _service = service;

        [HttpPost]
        [Route("")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SubscribeFormViewModel form)
        {
            if (!ModelState.IsValid)
            {
                TempData["SubscribeMessageError"] = ModelState.Values.SelectMany(v => v.Errors).First().ErrorMessage;
                TempData["SubscribeForm"] = System.Text.Json.JsonSerializer.Serialize(form);
            }
            else if (await _service.SubscribeAsync(form.Email))
            {
                TempData["SubscribeMessageOk"] = "Вы подписались на рассылку.";
            }
            else
            {
                TempData["SubscribeMessageError"] = "Этот адрес эл. почты уже подписан.";
            }
            return RedirectToAction("Index", "Home", null, "footer");
        }
    }
}