using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using DAL;
using Domain;
using BLL;

namespace WebApp.Pages_Recipes
{
    public class IndexModel : PageModel
    {
        private readonly RecipeDbContext _context;
        private readonly RecipeCalculations _recipeCalculations;

        public IndexModel(RecipeDbContext context)
        {
            _context = context;
            _recipeCalculations = new RecipeCalculations(context);
        }

        public IList<Recipe> Recipe { get; set; } = default!;
        public List<Ingredient> AvailableIngredients { get; set; } = [];

        // Filter properties (sticky filters)
        [BindProperty]
        public string? FilterName { get; set; }

        [BindProperty]
        public int? FilterIngredientId { get; set; }

        [BindProperty]
        public int? FilterPrepTimeMinutes { get; set; }

        [BindProperty]
        public EMealCourse? FilterMealCourse { get; set; }

        [BindProperty]
        public decimal? FilterCaloriesPerServing { get; set; }

        public async Task OnGetAsync()
        {
            await LoadRecipesAndIngredients();
        }

        public async Task OnPostAsync()
        {
            await LoadRecipesAndIngredients();
            ApplyFilters();
        }

        private async Task LoadRecipesAndIngredients()
        {
            Recipe = await _context.Recipes
                .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
                .ToListAsync();

            AvailableIngredients = await _context.Ingredients
                .OrderBy(i => i.Name)
                .ToListAsync();
        }

        private void ApplyFilters()
        {
            var filteredRecipes = Recipe.AsEnumerable();

            // Filter by name (case-insensitive)
            if (!string.IsNullOrWhiteSpace(FilterName))
            {
                filteredRecipes = filteredRecipes.Where(r =>
                    r.Name.Contains(FilterName, StringComparison.OrdinalIgnoreCase));
            }

            // Filter by ingredient
            if (FilterIngredientId.HasValue && FilterIngredientId > 0)
            {
                filteredRecipes = filteredRecipes.Where(r =>
                    r.RecipeIngredients.Any(ri => ri.IngredientId == FilterIngredientId));
            }

            // Filter by preparation time (less than)
            if (FilterPrepTimeMinutes.HasValue && FilterPrepTimeMinutes > 0)
            {
                filteredRecipes = filteredRecipes.Where(r =>
                    r.PreparationTimeInMinutes < FilterPrepTimeMinutes);
            }

            // Filter by meal course
            if (FilterMealCourse.HasValue)
            {
                filteredRecipes = filteredRecipes.Where(r =>
                    r.MealCourse == FilterMealCourse);
            }

            // Filter by calories per serving (less than)
            if (FilterCaloriesPerServing.HasValue && FilterCaloriesPerServing > 0)
            {
                filteredRecipes = filteredRecipes.Where(r =>
                    GetCaloriesPerServing(r) < FilterCaloriesPerServing);
            }

            Recipe = filteredRecipes.ToList();
        }

        public decimal GetCaloriesPerServing(Recipe recipe)
        {
            return _recipeCalculations.GetTotalCaloriesPerServing(recipe);
        }
    }
}
