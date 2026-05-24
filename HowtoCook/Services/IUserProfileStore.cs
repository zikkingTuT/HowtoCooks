using HowtoCook.Models;

namespace HowtoCook.Services
{
    public interface IUserProfileStore
    {
        UserProfile? GetProfile(string userName);

        UserProfile? SignIn(string userName, string password);

        bool VerifyPassword(string userName, string password);

        void UpdateProfile(string userName, string displayName, string? newPassword, string? avatarUrl);
    }
}
