namespace Domain;
using System.ComponentModel.DataAnnotations;

public class IngredientAllergen : BaseEntity
{
    public int IngredientId { get; set; }
    
    public Ingredient Ingredient { get; set; } = null!;

    [Display(Name = "Allergen Type")]
    public EAllergenType AllergenType { get; set; }
}