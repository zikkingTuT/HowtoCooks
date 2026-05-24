using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace HowtoCook.Models
{
    public class ProfileViewModel
    {
        [Display(Name = "当前账号")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "请输入昵称")]
        [StringLength(24, ErrorMessage = "昵称最多 24 个字符")]
        [Display(Name = "昵称")]
        public string DisplayName { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "当前密码")]
        public string CurrentPassword { get; set; } = string.Empty;

        [StringLength(32, MinimumLength = 6, ErrorMessage = "新密码长度需在 6 到 32 位之间")]
        [DataType(DataType.Password)]
        [Display(Name = "新密码")]
        public string NewPassword { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "确认新密码")]
        [Compare("NewPassword", ErrorMessage = "两次输入的新密码不一致")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Display(Name = "当前头像")]
        public string AvatarUrl { get; set; } = string.Empty;

        [Display(Name = "替换头像")]
        public IFormFile? AvatarFile { get; set; }
    }
}
