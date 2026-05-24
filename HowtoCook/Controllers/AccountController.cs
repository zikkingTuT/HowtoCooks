using HowtoCook.Models;
using HowtoCook.Services;
using Microsoft.AspNetCore.Mvc;

namespace HowtoCook.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserProfileStore _userProfileStore;

        public AccountController(IUserProfileStore userProfileStore)
        {
            _userProfileStore = userProfileStore;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _userProfileStore.SignIn(model.UserName);
            TempData["DashboardMessage"] = $"欢迎回来，{model.UserName}。你已经进入控制台主页。";
            return RedirectToAction("Index", "Dashboard");
        }
    }
}
