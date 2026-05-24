using System.Security.Claims;
using HowtoCook.Models;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace HowtoCook.Security
{
    public static class AuthPrincipalFactory
    {
        public static ClaimsPrincipal Create(UserProfile profile)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, profile.UserName),
                new(ClaimTypes.GivenName, profile.DisplayName),
                new(ClaimTypes.Role, profile.Role),
                new("avatar_url", profile.AvatarUrl)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            return new ClaimsPrincipal(identity);
        }
    }
}
