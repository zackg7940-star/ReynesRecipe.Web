using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReynesRecipe.Models.Entities
{
    public class Comment
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Text { get; set; } = string.Empty;


        // Foreign keys
        public Guid RecipeId { get; set; }
        public Guid UserId { get; set; }


        // Navigation
        public Recipe? Recipe { get; set; }
    }
}
