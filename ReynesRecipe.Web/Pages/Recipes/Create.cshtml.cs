using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ReynesRecipe.Contracts;
using ReynesRecipe.Models.Entities;

namespace ReynesRecipe.Web.Pages.Recipes
{
    public class CreateModel : PageModel
    {
        private readonly IRecipeService _service;

        public CreateModel(IRecipeService service)
        {
            _service = service;
        }

        [BindProperty]
        public Recipe Recipe { get; set; } = new Recipe();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            await _service.AddAsync(Recipe);

            return RedirectToPage("Index");
        }
    }
}
