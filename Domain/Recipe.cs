using System.ComponentModel.DataAnnotations;

namespace Domain;

public class Recipe : BaseEntity
{
    [Display(Name = "Name")]
    [MaxLength(200)]
    [Required]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Instructions")]
    [Required]
    [MaxLength(7000)]
    public string Instructions { get; set; } = string.Empty;

    [Display(Name = "Preparation Way")]
    public EPreparationWay PreparationWay { get; set; }

    [Display(Name = "Preparation Time (min)")]
    [Range(5, 480, ErrorMessage = "Preparation time must be between 5 and 480 minutes.")]
    public int PreparationTimeInMinutes { get; set; }

    [Display(Name = "Meal Course")]
    public EMealCourse MealCourse { get; set; }

    [Display(Name = "Base Servings")]
    [Range(1, 50, ErrorMessage = "Base servings must be between 1 and 50.")]
    public int BaseServings { get; set; }

    public List<RecipeIngredient> RecipeIngredients { get; set; } = [];
}