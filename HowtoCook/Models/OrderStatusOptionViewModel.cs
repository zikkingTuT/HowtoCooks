namespace HowtoCook.Models
{
    public class OrderStatusOptionViewModel
    {
        public OrderStatus Value { get; set; }

        public string Label { get; set; } = string.Empty;

        public string BadgeClass { get; set; } = string.Empty;
    }
}
