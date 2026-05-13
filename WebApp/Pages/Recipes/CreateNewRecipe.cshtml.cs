using System;
using System.Threading.Tasks;
using DAL;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebApp.Pages_Recipes
{
    public class CreateNewRecipeModel : RecipeCompositionPageModel
    {
        public CreateNewRecipeModel(RecipeDbContext context)
            : base(context)
        {
        }

        public async Task OnGetAsync()
        {
            await LoadIngredientOptionsAsync();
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

            Recipe.RecipeIngredients = SelectedIngredients
                .Select(i => new RecipeIngredient
                {
                    IngredientId = i.IngredientId,
                    AmountInReferenceUnits = i.AmountInReferenceUnits
                })
                .ToList();

            Context.Recipes.Add(Recipe);

            try
            {
                await Context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty,
                    "Could not save recipe. Please review ingredient selections and try again.");
                return Page();
            }

            return RedirectToPage("./Details", new { id = Recipe.Id });
        }
    }
}
