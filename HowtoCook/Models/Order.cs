namespace HowtoCook.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string TableLabel { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public List<OrderItem> Items { get; set; } = [];

        public int TotalQuantity => Items.Sum(x => x.Quantity);

        public decimal TotalAmount => Items.Sum(x => x.Subtotal);

        public Order Clone()
        {
            return new Order
            {
                Id = Id,
                CustomerName = CustomerName,
                TableLabel = TableLabel,
                CreatedAt = CreatedAt,
                Status = Status,
                Items = Items.Select(x => x.Clone()).ToList()
            };
        }
    }
}
