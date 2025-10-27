using System.Collections.Generic;
using System.Threading.Tasks;
using FUNewsManagementSystem.DataAccess.Entities;

namespace FUNewsManagementSystem.DataAccess.Repositories.Interfaces
{
    public interface INewsTagRepository
    {
        Task<IEnumerable<NewsTag>> GetTagsByArticleIdAsync(int newsArticleId);
        Task AddAsync(NewsTag newsTag);
        Task DeleteAsync(int newsArticleId, int tagId);
        Task DeleteByArticleIdAsync(int newsArticleId);
    }
}
