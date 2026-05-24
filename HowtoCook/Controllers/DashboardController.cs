using HowtoCook.Models;
using HowtoCook.Security;
using HowtoCook.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HowtoCook.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private static readonly string[] AllowedAvatarExtensions = [".jpg", ".jpeg", ".png", ".gif", ".webp"];

        private readonly IUserProfileStore _userProfileStore;
        private readonly IRecipeStore _recipeStore;
        private readonly IWebHostEnvironment _environment;

        public DashboardController(
            IUserProfileStore userProfileStore,
            IRecipeStore recipeStore,
            IWebHostEnvironment environment)
        {
            _userProfileStore = userProfileStore;
            _recipeStore = recipeStore;
            _environment = environment;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var profile = GetCurrentProfile();
            if (profile is null)
            {
                return RedirectToAction("Login", "Account");
            }

            var recipes = _recipeStore.GetAll();
            var model = new DashboardViewModel
            {
                UserName = profile.UserName,
                DisplayName = profile.DisplayName,
                AvatarUrl = profile.AvatarUrl,
                RecipeCount = recipes.Count,
                FavoriteCount = 42,
                WeeklyPlanCount = 6,
                MenuItems = recipes.ToList()
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Profile()
        {
            var profile = GetCurrentProfile();
            if (profile is null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View(new ProfileViewModel
            {
                UserName = profile.UserName,
                DisplayName = profile.DisplayName,
                AvatarUrl = profile.AvatarUrl
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            var profile = GetCurrentProfile();
            if (profile is null)
            {
                return RedirectToAction("Login", "Account");
            }

            model.UserName = profile.UserName;
            model.AvatarUrl = profile.AvatarUrl;

            if (!string.IsNullOrWhiteSpace(model.NewPassword) &&
                !_userProfileStore.VerifyPassword(profile.UserName, model.CurrentPassword))
            {
                ModelState.AddModelError(nameof(ProfileViewModel.CurrentPassword), "当前密码不正确");
            }

            if (model.AvatarFile is { Length: > 0 })
            {
                var extension = Path.GetExtension(model.AvatarFile.FileName).ToLowerInvariant();
                if (!AllowedAvatarExtensions.Contains(extension))
                {
                    ModelState.AddModelError(nameof(ProfileViewModel.AvatarFile), "头像仅支持 jpg、png、gif 或 webp 图片");
                }

                if (model.AvatarFile.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError(nameof(ProfileViewModel.AvatarFile), "头像大小不能超过 2MB");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var avatarUrl = await SaveAvatarAsync(model.AvatarFile, profile.AvatarUrl);
            _userProfileStore.UpdateProfile(
                profile.UserName,
                model.DisplayName.Trim(),
                string.IsNullOrWhiteSpace(model.NewPassword) ? null : model.NewPassword,
                avatarUrl);

            var updatedProfile = _userProfileStore.GetProfile(profile.UserName);
            if (updatedProfile is not null)
            {
                var authResult = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    AuthPrincipalFactory.Create(updatedProfile),
                    authResult.Properties);
            }

            TempData["ProfileMessage"] = "个人资料已更新。";
            return RedirectToAction(nameof(Profile));
        }

        private UserProfile? GetCurrentProfile()
        {
            var userName = User.Identity?.Name;
            return string.IsNullOrWhiteSpace(userName)
                ? null
                : _userProfileStore.GetProfile(userName);
        }

        private async Task<string?> SaveAvatarAsync(IFormFile? avatarFile, string currentAvatarUrl)
        {
            if (avatarFile is null || avatarFile.Length == 0)
            {
                return null;
            }

            var avatarsDirectory = Path.Combine(_environment.WebRootPath, "uploads", "avatars");
            Directory.CreateDirectory(avatarsDirectory);

            var extension = Path.GetExtension(avatarFile.FileName).ToLowerInvariant();
            var fileName = $"{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(avatarsDirectory, fileName);

            await using (var stream = System.IO.File.Create(filePath))
            {
                await avatarFile.CopyToAsync(stream);
            }

            DeletePreviousAvatar(currentAvatarUrl);
            return $"/uploads/avatars/{fileName}";
        }

        private void DeletePreviousAvatar(string currentAvatarUrl)
        {
            if (string.IsNullOrWhiteSpace(currentAvatarUrl) ||
                !currentAvatarUrl.StartsWith("/uploads/avatars/", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            var currentFileName = Path.GetFileName(currentAvatarUrl);
            var currentFilePath = Path.Combine(_environment.WebRootPath, "uploads", "avatars", currentFileName);

            if (System.IO.File.Exists(currentFilePath))
            {
                System.IO.File.Delete(currentFilePath);
            }
        }
    }
}
