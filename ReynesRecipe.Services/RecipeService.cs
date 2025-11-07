using ReynesRecipe.Contracts;
using ReynesRecipe.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReynesRecipe.Services
{
    public class RecipeService : IRecipeService
    {
        private readonly IRepository<Recipe> _repository;

        public RecipeService(IRepository<Recipe> repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Recipe>> GetAllAsync()
        {
            return await Task.FromResult(_repository.All().ToList());
        }

        public async Task<Recipe?> GetByIdAsync(Guid id)
        {
            return await Task.FromResult(
                _repository.Find(r => r.Id == id).FirstOrDefault()
            );
        }

        public async Task AddAsync(Recipe entity)
        {
            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAsync(Recipe entity)
        {
            _repository.Update(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var recipe = _repository.Find(r => r.Id == id).FirstOrDefault();
            if (recipe == null) return;

            _repository.Delete(recipe);
            await _repository.SaveChangesAsync();
        }
    }
}
