using ReynesRecipe.Contracts;
using ReynesRecipe.Models.Entities;

namespace ReynesRecipe.Services
{
    public class CommentService : ICommentService
    {
        private readonly IRepository<Comment> _repository;

        public CommentService(IRepository<Comment> repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Comment>> GetAllAsync()
        {
            return await Task.FromResult(_repository.All().ToList());
        }

        public async Task<Comment?> GetByIdAsync(Guid id)
        {
            return await Task.FromResult(
                _repository.Find(c => c.Id == id).FirstOrDefault()
            );
        }

        public async Task AddAsync(Comment entity)
        {
            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAsync(Comment entity)
        {
            _repository.Update(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var comment = _repository.Find(c => c.Id == id).FirstOrDefault();
            if (comment == null) return;

            _repository.Delete(comment);
            await _repository.SaveChangesAsync();
        }

    }
}
