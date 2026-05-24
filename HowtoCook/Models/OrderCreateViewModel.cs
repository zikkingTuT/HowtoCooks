using System.ComponentModel.DataAnnotations;

namespace HowtoCook.Models
{
    public class OrderCreateViewModel
    {
        [Required(ErrorMessage = "请输入点餐人")]
        [Display(Name = "点餐人")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "请输入桌号或备注")]
        [Display(Name = "桌号 / 备注")]
        public string TableLabel { get; set; } = string.Empty;

        public List<OrderMenuItemInputViewModel> MenuItems { get; set; } = [];

        public List<Order> RecentOrders { get; set; } = [];

        public List<OrderStatusOptionViewModel> StatusOptions { get; set; } = [];
    }
}
