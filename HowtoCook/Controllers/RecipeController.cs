using HowtoCook.Models;
using HowtoCook.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HowtoCook.Controllers
{
    [Authorize]
    public class RecipeController : Controller
    {
        private readonly IRecipeStore _recipeStore;

        public RecipeController(IRecipeStore recipeStore)
        {
            _recipeStore = recipeStore;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var recipes = _recipeStore.GetAll();
            var recipeCards = recipes.Select(MapCard).ToList();
            var featured = recipes.FirstOrDefault();

            var model = new RecipeListViewModel
            {
                TotalCount = recipeCards.Count,
                FeaturedTitle = featured?.Title ?? "开始整理你的第一道菜",
                FeaturedDescription = featured?.Description ?? "添加一条菜谱后，这里会自动展示推荐内容。",
                Recipes = recipeCards
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var recipe = _recipeStore.GetById(id);
            if (recipe is null)
            {
                return NotFound();
            }

            return View(recipe);
        }

        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public IActionResult Create()
        {
            return View(new RecipeEditViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "AdminOnly")]
        public IActionResult Create(RecipeEditViewModel model)
        {
            ValidateRecipeModel(model);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var recipe = ToRecipe(model);
            var created = _recipeStore.Add(recipe);

            TempData["RecipeMessage"] = $"已添加菜谱：{created.Title}";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }

        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public IActionResult Edit(int id)
        {
            var recipe = _recipeStore.GetById(id);
            if (recipe is null)
            {
                return NotFound();
            }

            return View(ToEditViewModel(recipe));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "AdminOnly")]
        public IActionResult Edit(int id, RecipeEditViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            ValidateRecipeModel(model);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var recipe = ToRecipe(model);
            if (!_recipeStore.Update(recipe))
            {
                return NotFound();
            }

            TempData["RecipeMessage"] = $"已更新菜谱：{recipe.Title}";
            return RedirectToAction(nameof(Details), new { id = recipe.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "AdminOnly")]
        public IActionResult Delete(int id)
        {
            var recipe = _recipeStore.GetById(id);
            if (recipe is null)
            {
                return NotFound();
            }

            _recipeStore.Delete(id);
            TempData["RecipeMessage"] = $"已删除菜谱：{recipe.Title}";
            return RedirectToAction(nameof(Index));
        }

        private void ValidateRecipeModel(RecipeEditViewModel model)
        {
            if (SplitLines(model.IngredientsText).Length == 0)
            {
                ModelState.AddModelError(nameof(RecipeEditViewModel.IngredientsText), "请至少填写一项食材");
            }

            if (SplitLines(model.StepsText).Length == 0)
            {
                ModelState.AddModelError(nameof(RecipeEditViewModel.StepsText), "请至少填写一个步骤");
            }
        }

        private static RecipeCardViewModel MapCard(Recipe recipe)
        {
            return new RecipeCardViewModel
            {
                Id = recipe.Id,
                Title = recipe.Title,
                Description = recipe.Description,
                Difficulty = recipe.Difficulty,
                TimeText = recipe.TimeText,
                ServingText = recipe.ServingText,
                AccentClass = recipe.AccentClass,
                Tags = [.. recipe.Tags]
            };
        }

        private static RecipeEditViewModel ToEditViewModel(Recipe recipe)
        {
            return new RecipeEditViewModel
            {
                Id = recipe.Id,
                Title = recipe.Title,
                Description = recipe.Description,
                Difficulty = recipe.Difficulty,
                TimeText = recipe.TimeText,
                ServingText = recipe.ServingText,
                Price = recipe.Price,
                AccentClass = recipe.AccentClass,
                TagsText = string.Join("，", recipe.Tags),
                IngredientsText = string.Join(Environment.NewLine, recipe.Ingredients),
                StepsText = string.Join(Environment.NewLine, recipe.Steps)
            };
        }

        private static Recipe ToRecipe(RecipeEditViewModel model)
        {
            return new Recipe
            {
                Id = model.Id,
                Title = model.Title.Trim(),
                Description = model.Description.Trim(),
                Difficulty = model.Difficulty.Trim(),
                TimeText = model.TimeText.Trim(),
                ServingText = model.ServingText.Trim(),
                Price = model.Price,
                AccentClass = model.AccentClass,
                Tags = SplitTags(model.TagsText),
                Ingredients = SplitLines(model.IngredientsText),
                Steps = SplitLines(model.StepsText)
            };
        }

        private static string[] SplitTags(string raw)
        {
            return raw
                .Split([',', '，'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }

        private static string[] SplitLines(string raw)
        {
            return raw
                .Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToArray();
        }
    }
}
