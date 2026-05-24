using HowtoCook.Models;

namespace HowtoCook.Services
{
    public class UserProfileStore : IUserProfileStore
    {
        private readonly object _syncRoot = new();
        private readonly UserProfile _profile = new();

        public UserProfile GetProfile()
        {
            lock (_syncRoot)
            {
                return _profile.Clone();
            }
        }

        public void SignIn(string userName)
        {
            lock (_syncRoot)
            {
                var oldUserName = _profile.UserName;
                _profile.UserName = userName;

                if (string.IsNullOrWhiteSpace(_profile.DisplayName) || _profile.DisplayName == oldUserName)
                {
                    _profile.DisplayName = userName;
                }
            }
        }

        public bool VerifyPassword(string password)
        {
            lock (_syncRoot)
            {
                return _profile.Password == password;
            }
        }

        public void UpdateProfile(string displayName, string? newPassword, string? avatarUrl)
        {
            lock (_syncRoot)
            {
                _profile.DisplayName = displayName;

                if (!string.IsNullOrWhiteSpace(newPassword))
                {
                    _profile.Password = newPassword;
                }

                if (!string.IsNullOrWhiteSpace(avatarUrl))
                {
                    _profile.AvatarUrl = avatarUrl;
                }
            }
        }
    }
}
