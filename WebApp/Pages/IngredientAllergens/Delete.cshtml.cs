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
    public class DeleteModel : PageModel
    {
        private readonly DAL.RecipeDbContext _context;

        public DeleteModel(DAL.RecipeDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public IngredientAllergen IngredientAllergen { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ingredientallergen = await _context.IngredientAllergens.FirstOrDefaultAsync(m => m.Id == id);

            if (ingredientallergen is not null)
            {
                IngredientAllergen = ingredientallergen;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ingredientallergen = await _context.IngredientAllergens.FindAsync(id);
            if (ingredientallergen != null)
            {
                IngredientAllergen = ingredientallergen;
                _context.IngredientAllergens.Remove(IngredientAllergen);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
