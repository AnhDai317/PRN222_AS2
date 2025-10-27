using FUNewsManagementSystem.DataAccess.Entities;

namespace FUNewsManagementSystem.BusinessLogic.Interfaces
{
    public interface ICommentService
    {
        Task<IEnumerable<Comment>> GetAllAsync();
        Task<Comment?> GetByIdAsync(int id);
        Task<IEnumerable<Comment>> GetByArticleIdAsync(int articleId);
        Task AddAsync(Comment comment);
        Task DeleteAsync(int id);
    }
}
