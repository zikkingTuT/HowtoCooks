using HowtoCook.Models;
using HowtoCook.Security;
using HowtoCook.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HowtoCook.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly IUserProfileStore _userProfileStore;

        public AccountController(IUserProfileStore userProfileStore)
        {
            _userProfileStore = userProfileStore;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            return View(new LoginViewModel
            {
                ReturnUrl = returnUrl
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var profile = _userProfileStore.SignIn(model.UserName.Trim(), model.Password);
            if (profile is null)
            {
                ModelState.AddModelError(string.Empty, "账号或密码不正确。");
                return View(model);
            }

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                AuthPrincipalFactory.Create(profile),
                new AuthenticationProperties
                {
                    IsPersistent = model.RememberMe
                });

            TempData["DashboardMessage"] = $"欢迎回来，{profile.DisplayName}。";

            if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            return RedirectToAction("Index", "Dashboard");
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
