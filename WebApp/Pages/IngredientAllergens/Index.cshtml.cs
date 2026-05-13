using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using DAL;
using Domain;

namespace WebApp.Pages_IngredientAllergens
{
    public class IndexModel : PageModel
    {
        private readonly DAL.RecipeDbContext _context;

        public IndexModel(DAL.RecipeDbContext context)
        {
            _context = context;
        }

        public IList<IngredientAllergen> IngredientAllergen { get;set; } = default!;

        public async Task OnGetAsync()
        {
            IngredientAllergen = await _context.IngredientAllergens
                .Include(i => i.Ingredient).ToListAsync();
        }
    }
}
