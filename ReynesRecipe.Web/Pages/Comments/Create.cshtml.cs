using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ReynesRecipe.Contracts;
using ReynesRecipe.Models.Entities;

namespace ReynesRecipe.Web.Pages.Comments
{
    public class CreateModel : PageModel
    {
        private readonly ICommentService _commentService;

        public CreateModel(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [BindProperty]
        public Comment Comment { get; set; } = new Comment();

        [BindProperty(SupportsGet = true)]
        public Guid RecipeId { get; set; }

        public void OnGet()
        {
            Comment.RecipeId = RecipeId;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            Comment.RecipeId = RecipeId;
            Comment.UserId = Guid.NewGuid(); // temporary user ID (no auth system yet)

            await _commentService.AddAsync(Comment);

            return RedirectToPage("/Recipes/Details", new { id = RecipeId });
        }
    }
}
