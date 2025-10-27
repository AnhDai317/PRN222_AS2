 using System.Collections.Generic;
using System.Threading.Tasks;
using FUNewsManagementSystem.DataAccess.Entities;

namespace FUNewsManagementSystem.BusinessLogic.Interfaces
{
    public interface INewsTagService
    {
        Task<IEnumerable<NewsTag>> GetTagsByArticleIdAsync(int newsArticleId);
        Task AddAsync(NewsTag newsTag);
        Task DeleteAsync(int newsArticleId, int tagId);
        Task DeleteByArticleIdAsync(int newsArticleId);
        Task AddTagsToArticleAsync(int articleId, List<int> tagIds);

    }
}
