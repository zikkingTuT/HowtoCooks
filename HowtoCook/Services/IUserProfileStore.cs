using HowtoCook.Models;

namespace HowtoCook.Services
{
    public interface IUserProfileStore
    {
        UserProfile GetProfile();

        void SignIn(string userName);

        bool VerifyPassword(string password);

        void UpdateProfile(string displayName, string? newPassword, string? avatarUrl);
    }
}
