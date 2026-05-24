namespace HowtoCook.Models
{
    public class DashboardViewModel
    {
        public string UserName { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string AvatarUrl { get; set; } = string.Empty;

        public int RecipeCount { get; set; }

        public int FavoriteCount { get; set; }

        public int WeeklyPlanCount { get; set; }

        public List<Recipe> MenuItems { get; set; } = [];
    }
}
