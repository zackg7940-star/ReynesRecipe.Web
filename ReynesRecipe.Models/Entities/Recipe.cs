using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ReynesRecipe.Models.Entities
{
    public class Recipe
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string Ingredients { get; set; } = string.Empty;
        public string Instructions { get; set; } = string.Empty;


        public ICollection<Comment>? Comments { get; set; }
    }
}