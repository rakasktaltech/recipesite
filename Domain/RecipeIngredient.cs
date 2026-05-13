namespace Domain;
using System.ComponentModel.DataAnnotations;

public class RecipeIngredient : BaseEntity
{
    public int RecipeId { get; set; }

    public Recipe Recipe { get; set; } = null!;

    public int IngredientId { get; set; }

    public Ingredient Ingredient { get; set; } = null!;

    [Range(1, 1000, ErrorMessage = "Amount in reference units must be between 1 and 1000.")]
    public int AmountInReferenceUnits { get; set; }
}