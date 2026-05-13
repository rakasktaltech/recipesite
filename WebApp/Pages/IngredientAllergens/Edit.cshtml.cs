using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DAL;
using Domain;

namespace WebApp.Pages_IngredientAllergens
{
    public class EditModel : PageModel
    {
        private readonly DAL.RecipeDbContext _context;

        public EditModel(DAL.RecipeDbContext context)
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

            var ingredientallergen =  await _context.IngredientAllergens.FirstOrDefaultAsync(m => m.Id == id);
            if (ingredientallergen == null)
            {
                return NotFound();
            }
            IngredientAllergen = ingredientallergen;
           ViewData["IngredientId"] = new SelectList(_context.Ingredients, "Id", "Name");
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(IngredientAllergen).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!IngredientAllergenExists(IngredientAllergen.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool IngredientAllergenExists(int id)
        {
            return _context.IngredientAllergens.Any(e => e.Id == id);
        }
    }
}
