using System.ComponentModel.DataAnnotations;

namespace HowtoCook.Models
{
    public class OrderMenuItemInputViewModel
    {
        public int RecipeId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string AccentClass { get; set; } = string.Empty;

        public string TimeText { get; set; } = string.Empty;

        public string ServingText { get; set; } = string.Empty;

        public decimal Price { get; set; }

        [Range(0, 99, ErrorMessage = "数量需在 0 到 99 之间")]
        public int Quantity { get; set; }
    }
}
