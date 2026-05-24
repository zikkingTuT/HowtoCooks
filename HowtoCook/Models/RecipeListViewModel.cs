namespace HowtoCook.Models
{
    public class RecipeListViewModel
    {
        public int TotalCount { get; set; }

        public string FeaturedTitle { get; set; } = string.Empty;

        public string FeaturedDescription { get; set; } = string.Empty;

        public List<RecipeCardViewModel> Recipes { get; set; } = [];
    }
}
