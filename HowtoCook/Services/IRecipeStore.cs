using HowtoCook.Models;

namespace HowtoCook.Services
{
    public interface IRecipeStore
    {
        IReadOnlyList<Recipe> GetAll();

        Recipe? GetById(int id);

        Recipe Add(Recipe recipe);

        bool Update(Recipe recipe);

        bool Delete(int id);
    }
}
