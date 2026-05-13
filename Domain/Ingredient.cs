using System.ComponentModel.DataAnnotations;

namespace Domain;

public class Ingredient: BaseEntity
{
    [Required]
    [MaxLength(250)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Measurement Unit (mu)")]
    public EMeasurementUnit MeasurementUnit { get; set; }

    [Display(Name = "Is an Allergen?")]
    public bool IsAllergen { get; set; }

    [Range(1, 1000, ErrorMessage = "Reference amount must be between 1 and 1000.")]
    [Display(Name = "Reference Amount (mu)")]
    public int ReferenceAmountInMeasurementUnit { get; set; }

    [Range(1, 5000, ErrorMessage = "Calories per reference amount must be between 0 and 5000.")]
    [Display(Name = "Calories per Reference Amount")]
    public int CaloriesPerReferenceAmount { get; set; }

    public List<IngredientAllergen> IngredientAllergens { get; set; } = [];

    public List<RecipeIngredient> RecipeIngredients { get; set; } = [];
}
