using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ReynesRecipe.Contracts;
using ReynesRecipe.Models.Entities;

namespace ReynesRecipe.Web.Pages.Recipes
{
    public class DetailsModel : PageModel
    {
        private readonly IRecipeService _service;

        public DetailsModel(IRecipeService service)
        {
            _service = service;
        }

        public Recipe? Recipe { get; set; }

        public async Task<IActionResult> OnGetAsync(Guid id)
        {
            Recipe = await _service.GetByIdAsync(id);

            if (Recipe == null)
                return NotFound();

            return Page();
        }
    }
}
