using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResortBase.Extensions;
using ResortBase.Services;
using ResortBase.Models.View;

namespace ResortBase.Controllers
{
    [Authorize]
    [Route("profile")]
    public class ProfileController : Controller
    {
        private readonly IProfileService _service;

        public ProfileController(IProfileService service) => _service = service;

        [HttpGet]
        [Route("")]
        public IActionResult Index() => RedirectToAction(nameof(Data));

        [HttpGet]
        [Route("data")]
        public async Task<IActionResult> Data()
        {
            var model = await _service.GetDataAsync(User.GetUserId());
            return model == null ? NotFound() : View(model);
        }

        [HttpPost]
        [Route("data")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Data(ProfileDataViewModel form)
        {
            if (!ModelState.IsValid) return View(form);

            await _service.UpdateDataAsync(User.GetUserId(), form);
            TempData["ProfileOk"] = "Данные сохранены.";
            return RedirectToAction(nameof(Data));
        }

        [HttpGet]
        [Route("bank")]
        public async Task<IActionResult> Bank()
        {
            var model = await _service.GetBankAsync(User.GetUserId());
            return model == null ? NotFound() : View(model);
        }

        [HttpPost]
        [Route("bank")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Bank(ProfileBankViewModel form)
        {
            if (!ModelState.IsValid) return View(form);

            await _service.UpdateBankAsync(User.GetUserId(), form);
            TempData["ProfileOk"] = "Реквизиты сохранены.";
            return RedirectToAction(nameof(Bank));
        }

        [HttpGet]
        [Route("history")]
        public async Task<IActionResult> History()
        {
            return View(await _service.GetHistoryAsync(User.GetUserId()));
        }
    }
}