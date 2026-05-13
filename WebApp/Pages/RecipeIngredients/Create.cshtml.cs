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

namespace WebApp.Pages_RecipeIngredients
{
    public class CreateModel : PageModel
    {
        private readonly DAL.RecipeDbContext _context;

        public CreateModel(DAL.RecipeDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            PopulateSelectLists();
            return Page();
        }

        [BindProperty]
        public RecipeIngredient RecipeIngredient { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            // Navigation properties are not posted from the form; only FK values are needed.
            ModelState.Remove("RecipeIngredient.Recipe");
            ModelState.Remove("RecipeIngredient.Ingredient");

            if (!ModelState.IsValid)
            {
                PopulateSelectLists();
                return Page();
            }

            _context.RecipeIngredients.Add(RecipeIngredient);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty,
                    "This recipe-ingredient combination already exists.");
                PopulateSelectLists();
                return Page();
            }

            return RedirectToPage("./Index");
        }

        private void PopulateSelectLists()
        {
            ViewData["IngredientId"] = new SelectList(_context.Ingredients, "Id", "Name");
            ViewData["RecipeId"] = new SelectList(_context.Recipes, "Id", "Instructions");
        }
    }
}
