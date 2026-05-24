namespace HowtoCook.Models
{
    public class OrderItem
    {
        public int RecipeId { get; set; }

        public string RecipeTitle { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal Subtotal => UnitPrice * Quantity;

        public OrderItem Clone()
        {
            return new OrderItem
            {
                RecipeId = RecipeId,
                RecipeTitle = RecipeTitle,
                Quantity = Quantity,
                UnitPrice = UnitPrice
            };
        }
    }
}
