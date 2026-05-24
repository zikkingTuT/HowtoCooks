namespace HowtoCook.Models
{
    public class RecipeCardViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Difficulty { get; set; } = string.Empty;

        public string TimeText { get; set; } = string.Empty;

        public string ServingText { get; set; } = string.Empty;

        public string AccentClass { get; set; } = string.Empty;

        public string[] Tags { get; set; } = [];
    }
}
