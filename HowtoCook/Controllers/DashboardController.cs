using HowtoCook.Models;
using HowtoCook.Services;
using Microsoft.AspNetCore.Mvc;

namespace HowtoCook.Controllers
{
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
            var profile = _userProfileStore.GetProfile();
            var model = new DashboardViewModel
            {
                UserName = profile.UserName,
                DisplayName = profile.DisplayName,
                AvatarUrl = profile.AvatarUrl,
                RecipeCount = _recipeStore.GetAll().Count,
                FavoriteCount = 42,
                WeeklyPlanCount = 6
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Profile()
        {
            return View(BuildProfileViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            var profile = _userProfileStore.GetProfile();
            model.UserName = profile.UserName;
            model.AvatarUrl = profile.AvatarUrl;

            if (!string.IsNullOrWhiteSpace(model.NewPassword) &&
                !_userProfileStore.VerifyPassword(model.CurrentPassword))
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
                model.DisplayName,
                string.IsNullOrWhiteSpace(model.NewPassword) ? null : model.NewPassword,
                avatarUrl);

            TempData["ProfileMessage"] = "个人资料已更新。";
            return RedirectToAction(nameof(Profile));
        }

        private ProfileViewModel BuildProfileViewModel()
        {
            var profile = _userProfileStore.GetProfile();
            return new ProfileViewModel
            {
                UserName = profile.UserName,
                DisplayName = profile.DisplayName,
                AvatarUrl = profile.AvatarUrl
            };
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
