using System.Text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BLL;
using DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Domain;

namespace WebApp.Pages_Recipes
{
    public class DetailsModel : PageModel
    {
        private readonly RecipeDbContext _context;
        private readonly RecipeCalculations _recipeCalculations;

        public DetailsModel(RecipeDbContext context)
        {
            _context = context;
            _recipeCalculations = new RecipeCalculations(context);
        }

        public Recipe Recipe { get; set; } = default!;

        public List<IngredientOptionViewModel> AvailableIngredients { get; set; } = [];
        public List<AdjustedIngredientViewModel> AdjustedIngredients { get; set; } = [];

        public List<EAllergenType> PresentAllergenTypes { get; set; } = [];

        [BindProperty]
        public int TargetServings { get; set; }

        [BindProperty]
        public int IngredientToAddId { get; set; }

        [BindProperty]
        public int IngredientAmountToAdd { get; set; } = 1;

        [BindProperty]
        public List<AdjustedIngredientInput> WorkingIngredients { get; set; } = [];

        public decimal AdjustedCaloriesPerServing { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipe = await LoadRecipeAsync(id.Value);
            if (recipe is not null)
            {
                Recipe = recipe;
                TargetServings = Recipe.BaseServings;
                WorkingIngredients = Recipe.RecipeIngredients
                    .Select(ri => new AdjustedIngredientInput
                    {
                        IngredientId = ri.IngredientId,
                        AmountInReferenceUnits = ri.AmountInReferenceUnits
                    })
                    .ToList();

                await BuildAdjustmentViewAsync();

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAdjustAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            return await RenderAdjustedPageAsync(id.Value);
        }

        public async Task<IActionResult> OnPostAddIngredientAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipe = await LoadRecipeAsync(id.Value);
            if (recipe is null)
            {
                return NotFound();
            }

            Recipe = recipe;

            if (TargetServings <= 0)
            {
                TargetServings = Recipe.BaseServings;
            }

            if (IngredientToAddId <= 0)
            {
                ModelState.AddModelError(nameof(IngredientToAddId), "Please select an ingredient to add.");
                return await RenderAdjustedPageAsync(id.Value);
            }

            if (IngredientAmountToAdd <= 0)
            {
                ModelState.AddModelError(nameof(IngredientAmountToAdd), "Amount must be greater than 0.");
                return await RenderAdjustedPageAsync(id.Value);
            }

            var servingRatio = TargetServings > 0 ? (decimal)TargetServings : 1m;
            var baseAmountToAdd = (int)Math.Round(IngredientAmountToAdd * (Recipe.BaseServings / servingRatio));
            if (baseAmountToAdd <= 0)
            {
                baseAmountToAdd = 1;
            }

            var existingIngredient = WorkingIngredients.FirstOrDefault(i => i.IngredientId == IngredientToAddId);
            if (existingIngredient is null)
            {
                WorkingIngredients.Add(new AdjustedIngredientInput
                {
                    IngredientId = IngredientToAddId,
                    AmountInReferenceUnits = baseAmountToAdd
                });
            }
            else
            {
                existingIngredient.AmountInReferenceUnits += baseAmountToAdd;
            }

            IngredientToAddId = 0;
            IngredientAmountToAdd = 1;

            return await RenderAdjustedPageAsync(id.Value);
        }

        public async Task<IActionResult> OnPostRemoveIngredientAsync(int? id, int ingredientId)
        {
            if (id == null)
            {
                return NotFound();
            }

            WorkingIngredients = WorkingIngredients
                .Where(i => i.IngredientId != ingredientId)
                .ToList();

            return await RenderAdjustedPageAsync(id.Value);
        }

        public async Task<IActionResult> OnPostUpdateRecipeAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipe = await LoadRecipeAsync(id.Value);
            if (recipe is null)
            {
                return NotFound();
            }

            Recipe = recipe;

            if (TargetServings <= 0)
            {
                ModelState.AddModelError(nameof(TargetServings), "Servings must be greater than 0.");
                return await RenderAdjustedPageAsync(id.Value);
            }

            WorkingIngredients = WorkingIngredients
                .Where(i => i.IngredientId > 0 && i.AmountInReferenceUnits > 0)
                .GroupBy(i => i.IngredientId)
                .Select(g => new AdjustedIngredientInput
                {
                    IngredientId = g.Key,
                    AmountInReferenceUnits = g.Sum(x => x.AmountInReferenceUnits)
                })
                .ToList();

            await BuildAdjustmentViewAsync();

            recipe.BaseServings = TargetServings;

            _context.RecipeIngredients.RemoveRange(recipe.RecipeIngredients);
            recipe.RecipeIngredients = AdjustedIngredients
                .Select(ai => new RecipeIngredient
                {
                    IngredientId = ai.IngredientId,
                    AmountInReferenceUnits = ai.AdjustedAmountInReferenceUnits
                })
                .ToList();

            await _context.SaveChangesAsync();

            return RedirectToPage("./Details", new { id = recipe.Id });
        }

        private async Task<IActionResult> RenderAdjustedPageAsync(int recipeId)
        {
            var recipe = await LoadRecipeAsync(recipeId);
            if (recipe is null)
            {
                return NotFound();
            }

            Recipe = recipe;

            if (TargetServings <= 0)
            {
                ModelState.AddModelError(nameof(TargetServings), "Servings must be greater than 0.");
                TargetServings = Recipe.BaseServings;
            }

            WorkingIngredients = WorkingIngredients
                .Where(i => i.IngredientId > 0 && i.AmountInReferenceUnits > 0)
                .GroupBy(i => i.IngredientId)
                .Select(g => new AdjustedIngredientInput
                {
                    IngredientId = g.Key,
                    AmountInReferenceUnits = g.Sum(x => x.AmountInReferenceUnits)
                })
                .ToList();

            await BuildAdjustmentViewAsync();
            return Page();
        }

        private async Task<Recipe?> LoadRecipeAsync(int recipeId)
        {
            return await _context.Recipes
                .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
                .FirstOrDefaultAsync(m => m.Id == recipeId);
        }

        private async Task BuildAdjustmentViewAsync()
        {
            AvailableIngredients = await _context.Ingredients
                .OrderBy(i => i.Name)
                .Select(i => new IngredientOptionViewModel
                {
                    Id = i.Id,
                    Name = i.Name,
                    MeasurementUnit = i.MeasurementUnit,
                    ReferenceAmountInMeasurementUnit = i.ReferenceAmountInMeasurementUnit,
                    CaloriesPerReferenceAmount = i.CaloriesPerReferenceAmount
                })
                .ToListAsync();

            if (TargetServings <= 0)
            {
                TargetServings = Recipe.BaseServings;
            }

            var ingredientById = AvailableIngredients.ToDictionary(i => i.Id);
            AdjustedIngredients = WorkingIngredients
                .Where(w => ingredientById.ContainsKey(w.IngredientId))
                .Select(w =>
                {
                    var option = ingredientById[w.IngredientId];
                    var scaledAmount = (int)Math.Round((decimal)w.AmountInReferenceUnits * TargetServings / Recipe.BaseServings);
                    if (scaledAmount <= 0)
                    {
                        scaledAmount = 1;
                    }

                    return new AdjustedIngredientViewModel
                    {
                        IngredientId = option.Id,
                        Name = option.Name,
                        MeasurementUnit = option.MeasurementUnit,
                        ReferenceAmountInMeasurementUnit = option.ReferenceAmountInMeasurementUnit,
                        CaloriesPerReferenceAmount = option.CaloriesPerReferenceAmount,
                        BaseAmountInReferenceUnits = w.AmountInReferenceUnits,
                        AdjustedAmountInReferenceUnits = scaledAmount
                    };
                })
                .OrderBy(i => i.Name)
                .ToList();

            var tempRecipe = new Recipe
            {
                BaseServings = TargetServings,
                RecipeIngredients = AdjustedIngredients.Select(ai => new RecipeIngredient
                {
                    AmountInReferenceUnits = ai.AdjustedAmountInReferenceUnits,
                    Ingredient = new Ingredient
                    {
                        CaloriesPerReferenceAmount = ai.CaloriesPerReferenceAmount
                    }
                }).ToList()
            };

            AdjustedCaloriesPerServing = _recipeCalculations.GetTotalCaloriesPerServing(tempRecipe);

            // Compute unique allergen types present in adjusted ingredient list
            var ingredientIds = AdjustedIngredients.Select(ai => ai.IngredientId).ToList();
            var allergenTypes = await _context.IngredientAllergens
                .Where(ia => ingredientIds.Contains(ia.IngredientId))
                .Select(ia => ia.AllergenType)
                .Distinct()
                .ToListAsync();
            PresentAllergenTypes = allergenTypes.OrderBy(a => a).ToList();
        }

        public class AdjustedIngredientInput
        {
            public int IngredientId { get; set; }
            public int AmountInReferenceUnits { get; set; }
        }

        public class AdjustedIngredientViewModel
        {
            public int IngredientId { get; set; }
            public string Name { get; set; } = string.Empty;
            public EMeasurementUnit MeasurementUnit { get; set; }
            public int ReferenceAmountInMeasurementUnit { get; set; }
            public int CaloriesPerReferenceAmount { get; set; }
            public int BaseAmountInReferenceUnits { get; set; }
            public int AdjustedAmountInReferenceUnits { get; set; }
        }

        public class IngredientOptionViewModel
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public EMeasurementUnit MeasurementUnit { get; set; }
            public int ReferenceAmountInMeasurementUnit { get; set; }
            public int CaloriesPerReferenceAmount { get; set; }
        }
    }
}
