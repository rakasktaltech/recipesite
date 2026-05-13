using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DAL;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace WebApp.Pages_Recipes
{
    public abstract class RecipeCompositionPageModel : PageModel
    {
        protected RecipeCompositionPageModel(RecipeDbContext context)
        {
            Context = context;
        }

        protected RecipeDbContext Context { get; }

        [BindProperty]
        public Recipe Recipe { get; set; } = new();

        [BindProperty]
        public List<SelectedIngredientInput> SelectedIngredients { get; set; } = [];

        [BindProperty]
        public int IngredientToAddId { get; set; }

        public IReadOnlyList<IngredientOptionViewModel> IngredientOptions { get; private set; } = [];

        public IEnumerable<SelectListItem> IngredientSelectList =>
            IngredientOptions.Select(i => new SelectListItem(i.Name, i.Id.ToString()));

        public async Task<IActionResult> OnPostAddIngredientAsync()
        {
            await LoadIngredientOptionsAsync();
            RemoveRecipeValidationFromModelState();

            if (!IngredientOptions.Any(i => i.Id == IngredientToAddId))
            {
                ModelState.AddModelError(nameof(IngredientToAddId), "Please select a valid ingredient.");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var existingRow = SelectedIngredients.FirstOrDefault(i => i.IngredientId == IngredientToAddId);
            if (existingRow is not null)
            {
                var mergedAmount = existingRow.AmountInReferenceUnits + 1;
                if (mergedAmount > 1000)
                {
                    ModelState.AddModelError(nameof(IngredientToAddId),
                        "Merged amount cannot exceed 1000 reference units.");
                    return Page();
                }

                existingRow.AmountInReferenceUnits = mergedAmount;
            }
            else
            {
                SelectedIngredients.Add(new SelectedIngredientInput
                {
                    IngredientId = IngredientToAddId,
                    AmountInReferenceUnits = 1
                });
            }

            IngredientToAddId = 0;

            return Page();
        }

        public async Task<IActionResult> OnPostRemoveIngredientAsync(int index)
        {
            await LoadIngredientOptionsAsync();
            RemoveRecipeValidationFromModelState();
            RemoveAddIngredientValidationFromModelState();

            if (index < 0 || index >= SelectedIngredients.Count)
            {
                ModelState.AddModelError(string.Empty, "Could not remove ingredient row.");
                return Page();
            }

            SelectedIngredients.RemoveAt(index);
            return Page();
        }

        public IngredientOptionViewModel? GetIngredientOption(int ingredientId)
        {
            return IngredientOptions.FirstOrDefault(i => i.Id == ingredientId);
        }

        public int? GetTotalAmount(SelectedIngredientInput selectedIngredient)
        {
            var ingredient = GetIngredientOption(selectedIngredient.IngredientId);
            if (ingredient is null)
            {
                return null;
            }

            return ingredient.ReferenceAmountInMeasurementUnit * selectedIngredient.AmountInReferenceUnits;
        }

        protected async Task LoadIngredientOptionsAsync()
        {
            IngredientOptions = await Context.Ingredients
                .OrderBy(i => i.Name)
                .Select(i => new IngredientOptionViewModel
                {
                    Id = i.Id,
                    Name = i.Name,
                    ReferenceAmountInMeasurementUnit = i.ReferenceAmountInMeasurementUnit,
                    MeasurementUnit = i.MeasurementUnit
                })
                .ToListAsync();
        }

        protected void RemoveRecipeValidationFromModelState()
        {
            var recipeKeys = ModelState.Keys
                .Where(k => k.StartsWith("Recipe.", StringComparison.Ordinal))
                .ToList();

            foreach (var key in recipeKeys)
            {
                ModelState.Remove(key);
            }
        }

        protected void RemoveAddIngredientValidationFromModelState()
        {
            ModelState.Remove(nameof(IngredientToAddId));
        }

        protected void ValidateSelectedIngredients()
        {
            var validIngredientIds = IngredientOptions
                .Select(i => i.Id)
                .ToHashSet();

            for (var i = 0; i < SelectedIngredients.Count; i++)
            {
                var row = SelectedIngredients[i];

                if (!validIngredientIds.Contains(row.IngredientId))
                {
                    ModelState.AddModelError($"SelectedIngredients[{i}].IngredientId",
                        "Selected ingredient does not exist.");
                }

                if (row.AmountInReferenceUnits is < 1 or > 1000)
                {
                    ModelState.AddModelError($"SelectedIngredients[{i}].AmountInReferenceUnits",
                        "Amount in reference units must be between 1 and 1000.");
                }
            }

            var duplicateIds = SelectedIngredients
                .GroupBy(i => i.IngredientId)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToHashSet();

            if (duplicateIds.Count == 0)
            {
                return;
            }

            for (var i = 0; i < SelectedIngredients.Count; i++)
            {
                if (duplicateIds.Contains(SelectedIngredients[i].IngredientId))
                {
                    ModelState.AddModelError($"SelectedIngredients[{i}].IngredientId",
                        "Duplicate ingredient row detected. Remove duplicates and try again.");
                }
            }
        }
    }

    public class SelectedIngredientInput
    {
        public int IngredientId { get; set; }

        public int AmountInReferenceUnits { get; set; }
    }

    public class IngredientOptionViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int ReferenceAmountInMeasurementUnit { get; set; }

        public EMeasurementUnit MeasurementUnit { get; set; }
    }
}
