using HowtoCook.Models;

namespace HowtoCook.Services
{
    public class RecipeStore : IRecipeStore
    {
        private readonly object _syncRoot = new();
        private readonly List<Recipe> _recipes;
        private int _nextId;

        public RecipeStore()
        {
            _recipes = BuildSeedRecipes();
            _nextId = _recipes.Count == 0 ? 1 : _recipes.Max(x => x.Id) + 1;
        }

        public IReadOnlyList<Recipe> GetAll()
        {
            lock (_syncRoot)
            {
                return _recipes
                    .Select(x => x.Clone())
                    .OrderByDescending(x => x.Id)
                    .ToList();
            }
        }

        public Recipe? GetById(int id)
        {
            lock (_syncRoot)
            {
                return _recipes.FirstOrDefault(x => x.Id == id)?.Clone();
            }
        }

        public Recipe Add(Recipe recipe)
        {
            lock (_syncRoot)
            {
                var copy = recipe.Clone();
                copy.Id = _nextId++;
                _recipes.Add(copy);
                return copy.Clone();
            }
        }

        public bool Update(Recipe recipe)
        {
            lock (_syncRoot)
            {
                var existing = _recipes.FirstOrDefault(x => x.Id == recipe.Id);
                if (existing is null)
                {
                    return false;
                }

                existing.Title = recipe.Title;
                existing.Description = recipe.Description;
                existing.Difficulty = recipe.Difficulty;
                existing.TimeText = recipe.TimeText;
                existing.ServingText = recipe.ServingText;
                existing.AccentClass = recipe.AccentClass;
                existing.Tags = [.. recipe.Tags];
                existing.Ingredients = [.. recipe.Ingredients];
                existing.Steps = [.. recipe.Steps];
                return true;
            }
        }

        public bool Delete(int id)
        {
            lock (_syncRoot)
            {
                var existing = _recipes.FirstOrDefault(x => x.Id == id);
                if (existing is null)
                {
                    return false;
                }

                _recipes.Remove(existing);
                return true;
            }
        }

        private static List<Recipe> BuildSeedRecipes()
        {
            return
            [
                new Recipe
                {
                    Id = 1,
                    Title = "番茄牛腩锅",
                    Description = "酸甜开胃，适合周末一次炖好，分装成两到三顿。",
                    Difficulty = "家常进阶",
                    TimeText = "90 分钟",
                    ServingText = "3-4 人",
                    Price = 48m,
                    AccentClass = "recipe-accent-sunset",
                    Tags = ["炖煮", "下饭", "可备餐"],
                    Ingredients = ["牛腩 700g", "番茄 4 个", "洋葱 1 个", "土豆 2 个", "番茄膏 2 勺"],
                    Steps = ["牛腩冷水下锅焯水后冲净备用。", "番茄去皮切块，洋葱炒软后加入番茄炒出沙。", "加入牛腩和热水，小火慢炖约 60 分钟。", "放入土豆再炖 20 分钟，最后调盐出锅。"]
                },
                new Recipe
                {
                    Id = 2,
                    Title = "蒜香黄油虾",
                    Description = "蒜香足、出锅快，十几分钟就能完成的高满足感快手菜。",
                    Difficulty = "简单",
                    TimeText = "18 分钟",
                    ServingText = "2 人",
                    Price = 36m,
                    AccentClass = "recipe-accent-gold",
                    Tags = ["海鲜", "快手", "宴客"],
                    Ingredients = ["鲜虾 400g", "黄油 25g", "蒜末 4 瓣", "黑胡椒 少许", "柠檬 1/2 个"],
                    Steps = ["鲜虾开背去虾线，擦干水分。", "黄油融化后下蒜末炒香。", "放入鲜虾煎至两面变色，撒黑胡椒。", "挤少许柠檬汁，翻匀即可出锅。"]
                },
                new Recipe
                {
                    Id = 3,
                    Title = "黑椒鸡胸能量碗",
                    Description = "鸡胸、玉米、溏心蛋和时蔬搭配，适合午餐便当。",
                    Difficulty = "简单",
                    TimeText = "25 分钟",
                    ServingText = "2 人",
                    Price = 29m,
                    AccentClass = "recipe-accent-olive",
                    Tags = ["减脂", "便当", "高蛋白"],
                    Ingredients = ["鸡胸 2 块", "玉米粒 1 小碗", "西兰花 1/2 颗", "鸡蛋 2 个", "黑胡椒 适量"],
                    Steps = ["鸡胸切块后用盐和黑胡椒简单腌制。", "平底锅煎熟鸡胸，表面略微焦香。", "西兰花焯水，鸡蛋煮成溏心蛋。", "所有食材装碗，淋一点油醋汁即可。"]
                },
                new Recipe
                {
                    Id = 4,
                    Title = "香菇滑鸡煲仔饭",
                    Description = "锅巴香气很足，米饭和鸡肉的油脂会一起渗进底部。",
                    Difficulty = "家常进阶",
                    TimeText = "50 分钟",
                    ServingText = "2-3 人",
                    Price = 42m,
                    AccentClass = "recipe-accent-cocoa",
                    Tags = ["米饭", "砂锅", "周末"],
                    Ingredients = ["大米 2 杯", "鸡腿肉 2 只", "干香菇 8 朵", "生抽 2 勺", "蚝油 1 勺"],
                    Steps = ["大米提前浸泡 30 分钟，鸡腿肉切块腌制。", "砂锅煮米饭至七成熟。", "铺上鸡肉和香菇，小火焖至完全熟透。", "淋生抽和香油，焖 3 分钟再拌匀。"]
                },
                new Recipe
                {
                    Id = 5,
                    Title = "凉拌麻酱手撕鸡",
                    Description = "芝麻酱和蒜泥调成浓稠酱汁，夏天吃很清爽。",
                    Difficulty = "简单",
                    TimeText = "20 分钟",
                    ServingText = "2 人",
                    Price = 24m,
                    AccentClass = "recipe-accent-cream",
                    Tags = ["凉菜", "开胃", "低负担"],
                    Ingredients = ["鸡胸 1 块", "黄瓜 1 根", "芝麻酱 2 勺", "蒜末 2 瓣", "生抽 1 勺"],
                    Steps = ["鸡胸煮熟后放凉，顺着纹理撕成条。", "黄瓜拍碎切段备用。", "芝麻酱、生抽、蒜末和少量水调成酱汁。", "将鸡丝和黄瓜拌匀，淋上酱汁即可。"]
                },
                new Recipe
                {
                    Id = 6,
                    Title = "红烧排骨土豆",
                    Description = "偏经典的家常菜，土豆吸满汤汁以后特别适合拌饭。",
                    Difficulty = "家常经典",
                    TimeText = "60 分钟",
                    ServingText = "3 人",
                    Price = 39m,
                    AccentClass = "recipe-accent-rust",
                    Tags = ["红烧", "家常", "拌饭"],
                    Ingredients = ["排骨 600g", "土豆 2 个", "冰糖 1 小把", "生抽 2 勺", "老抽 1 勺"],
                    Steps = ["排骨焯水后控干，土豆切滚刀块。", "锅里炒糖色，下排骨翻炒上色。", "加入生抽、老抽和热水炖 35 分钟。", "放入土豆继续炖至软糯，收汁出锅。"]
                }
            ];
        }
    }
}
