using FUNewsManagementSystem.BusinessLogic.Interfaces;
using FUNewsManagementSystem.DataAccess.Entities;
using FUNewsManagementSystem.DataAccess.Repositories.Interfaces;

namespace FUNewsManagementSystem.BusinessLogic.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepo;

        public CommentService(ICommentRepository commentRepo)
        {
            _commentRepo = commentRepo;
        }

        public async Task<IEnumerable<Comment>> GetAllAsync()
        {
            return await _commentRepo.GetAllAsync();
        }

        public async Task<Comment?> GetByIdAsync(int id)
        {
            return await _commentRepo.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Comment>> GetByArticleIdAsync(int articleId)
        {
            return await _commentRepo.GetByArticleIdAsync(articleId);
        }

        public async Task AddAsync(Comment comment)
        {
            await _commentRepo.AddAsync(comment);
        }

        public async Task DeleteAsync(int id)
        {
            await _commentRepo.DeleteAsync(id);
        }
    }
}
