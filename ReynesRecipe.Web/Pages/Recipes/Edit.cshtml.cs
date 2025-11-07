using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ReynesRecipe.Contracts;
using ReynesRecipe.Models.Entities;

namespace ReynesRecipe.Web.Pages.Recipes
{
    public class EditModel : PageModel
    {
        private readonly IRecipeService _service;

        public EditModel(IRecipeService service)
        {
            _service = service;
        }

        [BindProperty]
        public Recipe Recipe { get; set; } = new Recipe();

        public async Task<IActionResult> OnGetAsync(Guid id)
        {
            var recipe = await _service.GetByIdAsync(id);
            if (recipe == null)
                return NotFound();

            Recipe = recipe;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            await _service.UpdateAsync(Recipe);
            return RedirectToPage("Index");
        }
    }
}
