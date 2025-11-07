using Microsoft.AspNetCore.Mvc.RazorPages;
using ReynesRecipe.Contracts;
using ReynesRecipe.Models.Entities;

namespace ReynesRecipe.Web.Pages.Recipes
{
    public class IndexModel : PageModel
    {
        private readonly IRecipeService _recipeService;

        public IndexModel(IRecipeService recipeService)
        {
            _recipeService = recipeService;
        }

        public IEnumerable<Recipe> Recipes { get; set; } = new List<Recipe>();

        public async Task OnGetAsync()
        {
            Recipes = await _recipeService.GetAllAsync();
        }
    }
}
