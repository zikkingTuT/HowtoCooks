namespace HowtoCook.Models
{
    public class UserProfile
    {
        public string UserName { get; set; } = "chef_lin";

        public string DisplayName { get; set; } = "料理练习生";

        public string Password { get; set; } = "123456";

        public string AvatarUrl { get; set; } = "/images/default-avatar.svg";

        public string Role { get; set; } = AppRoles.Admin;

        public UserProfile Clone()
        {
            return new UserProfile
            {
                UserName = UserName,
                DisplayName = DisplayName,
                Password = Password,
                AvatarUrl = AvatarUrl,
                Role = Role
            };
        }
    }
}
