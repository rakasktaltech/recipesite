using DAL;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace BLL;

public class RecipeCalculations
{
    private readonly RecipeDbContext _context;

    public RecipeCalculations(RecipeDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Calculates the total calories per serving based on ingredients and their amounts.
    /// Formula: (sum of ingredient calories * ingredient amount) / BaseServings
    /// </summary>
    public decimal GetTotalCaloriesPerServing(Recipe recipe)
    {
        if (recipe.BaseServings <= 0)
        {
            return 0;
        }

        var totalCalories = recipe.RecipeIngredients
            .Sum(ri => ri.Ingredient.CaloriesPerReferenceAmount * ri.AmountInReferenceUnits);

        return (decimal)totalCalories / recipe.BaseServings;
    }

    /// <summary>
    /// Recalculates ingredient amounts based on target servings.
    /// Adjusts all RecipeIngredient amounts proportionally and saves to database.
    /// </summary>
    public async Task<Recipe> RecalculateIngredientAmountsAsync(Recipe recipe, int targetServingsNr)
    {
        if (targetServingsNr <= 0)
        {
            throw new ArgumentException("Target servings must be greater than 0.", nameof(targetServingsNr));
        }

        if (recipe.BaseServings <= 0)
        {
            throw new InvalidOperationException("Recipe base servings must be greater than 0.");
        }

        // Load the recipe with its ingredients if not already loaded
        var recipeToUpdate = await _context.Recipes
            .Include(r => r.RecipeIngredients)
            .FirstOrDefaultAsync(r => r.Id == recipe.Id);

        if (recipeToUpdate is null)
        {
            throw new InvalidOperationException($"Recipe with ID {recipe.Id} not found.");
        }

        // Calculate the scaling factor
        var scalingFactor = (decimal)targetServingsNr / recipeToUpdate.BaseServings;

        // Recalculate all ingredient amounts
        foreach (var recipeIngredient in recipeToUpdate.RecipeIngredients)
        {
            var newAmount = (decimal)recipeIngredient.AmountInReferenceUnits * scalingFactor;
            recipeIngredient.AmountInReferenceUnits = (int)Math.Round(newAmount);
        }

        // Save changes
        await _context.SaveChangesAsync();

        return recipeToUpdate;
    }
}
