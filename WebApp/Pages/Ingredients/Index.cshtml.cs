using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using DAL;
using Domain;

namespace WebApp.Pages_Ingredients
{
    public class IndexModel : PageModel
    {
        private readonly DAL.RecipeDbContext _context;

        public IndexModel(DAL.RecipeDbContext context)
        {
            _context = context;
        }

        public IList<Ingredient> Ingredient { get; set; } = default!;

        // Filter properties
        [BindProperty]
        public string? FilterName { get; set; }

        [BindProperty]
        public EMeasurementUnit? FilterMeasurementUnit { get; set; }

        [BindProperty]
        public bool? FilterIsAllergen { get; set; }

        [BindProperty]
        public int? FilterCaloriesPerReferenceAmount { get; set; }

        public async Task OnGetAsync()
        {
            await LoadIngredients();
        }

        public async Task OnPostAsync()
        {
            await LoadIngredients();
            ApplyFilters();
        }

        private async Task LoadIngredients()
        {
            Ingredient = await _context.Ingredients.ToListAsync();
        }

        private void ApplyFilters()
        {
            var filtered = Ingredient.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(FilterName))
            {
                filtered = filtered.Where(i => i.Name.Contains(FilterName, StringComparison.OrdinalIgnoreCase));
            }

            if (FilterMeasurementUnit.HasValue)
            {
                filtered = filtered.Where(i => i.MeasurementUnit == FilterMeasurementUnit);
            }

            if (FilterIsAllergen.HasValue)
            {
                filtered = filtered.Where(i => i.IsAllergen == FilterIsAllergen);
            }

            if (FilterCaloriesPerReferenceAmount.HasValue && FilterCaloriesPerReferenceAmount > 0)
            {
                filtered = filtered.Where(i => i.CaloriesPerReferenceAmount < FilterCaloriesPerReferenceAmount);
            }

            Ingredient = filtered.ToList();
        }
    }
}
