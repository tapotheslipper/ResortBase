using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using ResortBase.Models.Entities;
using ResortBase.Services;
using ResortBase.Models.View;

namespace ResortBase.Controllers
{
    [Route("account")]
    public class AuthController : Controller
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService auth) => _auth = auth;

        [HttpGet]
        [Route("login")]
        public IActionResult Login(string? returnUrl) => View(new LoginViewModel { ReturnUrl = returnUrl });

        [HttpPost]
        [Route("login")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel form)
        {
            if (!ModelState.IsValid) return View(form);

            var user = await _auth.LoginAsync(form);
            if (user == null)
            {
                ModelState.AddModelError("", "Неверный адрес эл. почты или пароль");
                return View(form);
            }

            await SignInAsync(user);
            if (!string.IsNullOrEmpty(form.ReturnUrl) && Url.IsLocalUrl(form.ReturnUrl)) return Redirect(form.ReturnUrl);

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        [Route("register")]
        public IActionResult Register() => View(new RegisterViewModel());

        [HttpPost]
        [Route("register")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel form)
        {
            if (!ModelState.IsValid) return View(form);

            var user = await _auth.RegisterAsync(form);
            if (user == null)
            {
                ModelState.AddModelError(nameof(form.Email), "Этот адрес эл. почты уже зарегистрирован");
                return View(form);
            }

            await SignInAsync(user);
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [Route("logout")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        private Task SignInAsync(User user)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.FullName)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            return HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        }
    }
}