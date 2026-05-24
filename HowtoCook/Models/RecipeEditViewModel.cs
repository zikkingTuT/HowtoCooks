using System.ComponentModel.DataAnnotations;

namespace HowtoCook.Models
{
    public class RecipeEditViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "请输入菜谱名称")]
        [StringLength(40, ErrorMessage = "菜谱名称最多 40 个字符")]
        [Display(Name = "菜谱名称")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "请输入菜谱简介")]
        [StringLength(180, ErrorMessage = "菜谱简介最多 180 个字符")]
        [Display(Name = "菜谱简介")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "请输入难度")]
        [Display(Name = "难度")]
        public string Difficulty { get; set; } = string.Empty;

        [Required(ErrorMessage = "请输入耗时")]
        [Display(Name = "耗时")]
        public string TimeText { get; set; } = string.Empty;

        [Required(ErrorMessage = "请输入份量")]
        [Display(Name = "份量")]
        public string ServingText { get; set; } = string.Empty;

        [Range(0.01, 9999, ErrorMessage = "价格需大于 0")]
        [Display(Name = "价格")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "请选择卡片颜色")]
        [Display(Name = "卡片色板")]
        public string AccentClass { get; set; } = "recipe-accent-sunset";

        [Display(Name = "标签")]
        public string TagsText { get; set; } = string.Empty;

        [Display(Name = "食材清单")]
        public string IngredientsText { get; set; } = string.Empty;

        [Display(Name = "步骤说明")]
        public string StepsText { get; set; } = string.Empty;
    }
}
