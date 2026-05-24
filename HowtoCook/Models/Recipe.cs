namespace HowtoCook.Models
{
    public class Recipe
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Difficulty { get; set; } = string.Empty;

        public string TimeText { get; set; } = string.Empty;

        public string ServingText { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string AccentClass { get; set; } = "recipe-accent-sunset";

        public string[] Tags { get; set; } = [];

        public string[] Ingredients { get; set; } = [];

        public string[] Steps { get; set; } = [];

        public Recipe Clone()
        {
            return new Recipe
            {
                Id = Id,
                Title = Title,
                Description = Description,
                Difficulty = Difficulty,
                TimeText = TimeText,
                ServingText = ServingText,
                Price = Price,
                AccentClass = AccentClass,
                Tags = [.. Tags],
                Ingredients = [.. Ingredients],
                Steps = [.. Steps]
            };
        }
    }
}
