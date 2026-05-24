using HowtoCook.Models;
using HowtoCook.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HowtoCook.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IRecipeStore _recipeStore;
        private readonly IOrderStore _orderStore;

        public OrderController(IRecipeStore recipeStore, IOrderStore orderStore)
        {
            _recipeStore = recipeStore;
            _orderStore = orderStore;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(BuildOrderPageModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(OrderCreateViewModel model)
        {
            var pageModel = BuildOrderPageModel(model);

            if (!pageModel.MenuItems.Any(x => x.Quantity > 0))
            {
                ModelState.AddModelError(string.Empty, "请至少选择一份餐品");
            }

            if (!ModelState.IsValid)
            {
                return View(nameof(Index), pageModel);
            }

            var order = new Order
            {
                CustomerName = pageModel.CustomerName.Trim(),
                TableLabel = pageModel.TableLabel.Trim(),
                Items = pageModel.MenuItems
                    .Where(x => x.Quantity > 0)
                    .Select(x => new OrderItem
                    {
                        RecipeId = x.RecipeId,
                        RecipeTitle = x.Title,
                        Quantity = x.Quantity,
                        UnitPrice = x.Price
                    })
                    .ToList()
            };

            var created = _orderStore.Add(order);
            TempData["OrderMessage"] = $"已创建订单 #{created.Id}";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var order = _orderStore.GetById(id);
            if (order is null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "AdminOnly")]
        public IActionResult UpdateStatus(int id, OrderStatus status)
        {
            var order = _orderStore.GetById(id);
            if (order is null)
            {
                return NotFound();
            }

            _orderStore.UpdateStatus(id, status);
            TempData["OrderMessage"] = $"订单 #{id} 状态已更新为{OrderStatusMetadata.Get(status).Label}";
            return RedirectToAction(nameof(Details), new { id });
        }

        private OrderCreateViewModel BuildOrderPageModel(OrderCreateViewModel? source = null)
        {
            var quantityMap = source?.MenuItems.ToDictionary(x => x.RecipeId, x => x.Quantity) ?? [];
            var recipes = _recipeStore.GetAll();

            return new OrderCreateViewModel
            {
                CustomerName = source?.CustomerName ?? string.Empty,
                TableLabel = source?.TableLabel ?? string.Empty,
                MenuItems = recipes.Select(recipe => new OrderMenuItemInputViewModel
                {
                    RecipeId = recipe.Id,
                    Title = recipe.Title,
                    Description = recipe.Description,
                    AccentClass = recipe.AccentClass,
                    TimeText = recipe.TimeText,
                    ServingText = recipe.ServingText,
                    Price = recipe.Price,
                    Quantity = quantityMap.TryGetValue(recipe.Id, out var quantity) ? quantity : 0
                }).ToList(),
                RecentOrders = _orderStore.GetAll().Take(6).ToList(),
                StatusOptions = OrderStatusMetadata.GetAll().ToList()
            };
        }
    }
}
