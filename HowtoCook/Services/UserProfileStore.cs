using HowtoCook.Models;

namespace HowtoCook.Services
{
    public class UserProfileStore : IUserProfileStore
    {
        private readonly object _syncRoot = new();
        private readonly Dictionary<string, UserProfile> _profiles = new(StringComparer.OrdinalIgnoreCase)
        {
            ["chef_lin"] = new UserProfile
            {
                UserName = "chef_lin",
                DisplayName = "料理练习生",
                Password = "123456",
                AvatarUrl = "/images/default-avatar.svg",
                Role = AppRoles.Admin
            },
            ["guest_user"] = new UserProfile
            {
                UserName = "guest_user",
                DisplayName = "点餐用户",
                Password = "123456",
                AvatarUrl = "/images/default-avatar.svg",
                Role = AppRoles.User
            }
        };

        public UserProfile? GetProfile(string userName)
        {
            lock (_syncRoot)
            {
                return _profiles.TryGetValue(userName, out var profile)
                    ? profile.Clone()
                    : null;
            }
        }

        public UserProfile? SignIn(string userName, string password)
        {
            lock (_syncRoot)
            {
                if (!_profiles.TryGetValue(userName, out var profile) || profile.Password != password)
                {
                    return null;
                }

                return profile.Clone();
            }
        }

        public bool VerifyPassword(string userName, string password)
        {
            lock (_syncRoot)
            {
                return _profiles.TryGetValue(userName, out var profile) && profile.Password == password;
            }
        }

        public void UpdateProfile(string userName, string displayName, string? newPassword, string? avatarUrl)
        {
            lock (_syncRoot)
            {
                if (!_profiles.TryGetValue(userName, out var profile))
                {
                    return;
                }

                profile.DisplayName = displayName;

                if (!string.IsNullOrWhiteSpace(newPassword))
                {
                    profile.Password = newPassword;
                }

                if (!string.IsNullOrWhiteSpace(avatarUrl))
                {
                    profile.AvatarUrl = avatarUrl;
                }
            }
        }
    }
}
