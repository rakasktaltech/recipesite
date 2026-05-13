using System;
using System.Threading.Tasks;
using DAL;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebApp.Pages_Recipes
{
    public class EditModel : RecipeCompositionPageModel
    {
        public EditModel(RecipeDbContext context)
            : base(context)
        {
        }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            await LoadIngredientOptionsAsync();

            var recipe = await Context.Recipes
                .Include(r => r.RecipeIngredients)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (recipe == null)
            {
                return NotFound();
            }

            Recipe = recipe;
            SelectedIngredients = recipe.RecipeIngredients
                .Select(ri => new SelectedIngredientInput
                {
                    IngredientId = ri.IngredientId,
                    AmountInReferenceUnits = ri.AmountInReferenceUnits
                })
                .ToList();

            return Page();
        }

        public async Task<IActionResult> OnPostSaveAsync()
        {
            await LoadIngredientOptionsAsync();
            RemoveAddIngredientValidationFromModelState();
            ValidateSelectedIngredients();

            if (SelectedIngredients.Count == 0)
            {
                ModelState.AddModelError(string.Empty, "Please add at least one ingredient.");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var recipeToUpdate = await Context.Recipes
                .Include(r => r.RecipeIngredients)
                .FirstOrDefaultAsync(r => r.Id == Recipe.Id);

            if (recipeToUpdate is null)
            {
                return NotFound();
            }

            recipeToUpdate.Name = Recipe.Name;
            recipeToUpdate.Instructions = Recipe.Instructions;
            recipeToUpdate.PreparationWay = Recipe.PreparationWay;
            recipeToUpdate.PreparationTimeInMinutes = Recipe.PreparationTimeInMinutes;
            recipeToUpdate.MealCourse = Recipe.MealCourse;
            recipeToUpdate.BaseServings = Recipe.BaseServings;

            Context.RecipeIngredients.RemoveRange(recipeToUpdate.RecipeIngredients);
            recipeToUpdate.RecipeIngredients = SelectedIngredients
                .Select(i => new RecipeIngredient
                {
                    IngredientId = i.IngredientId,
                    AmountInReferenceUnits = i.AmountInReferenceUnits
                })
                .ToList();

            try
            {
                await Context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty,
                    "Could not save recipe changes. Please review ingredient selections and try again.");
                return Page();
            }

            return RedirectToPage("./Details", new { id = Recipe.Id });
        }
    }
}
