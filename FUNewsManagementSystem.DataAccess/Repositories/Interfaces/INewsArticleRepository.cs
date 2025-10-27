using FUNewsManagementSystem.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FUNewsManagementSystem.DataAccess.Repositories.Interfaces
{
    public interface INewsArticleRepository
    {
        Task<IEnumerable<NewsArticle>> GetAllAsync();
        Task<NewsArticle?> GetByIdAsync(int id);
        Task AddAsync(NewsArticle article);
        Task UpdateAsync(NewsArticle article);
        Task DeleteAsync(int id);
        Task<IEnumerable<NewsArticle>> SearchAsync(string keyword, short? categoryId, int? status, DateTime? startDate, DateTime? endDate);
        Task<int> GetCountByCategoryIdAsync(short categoryId);
        Task<IEnumerable<NewsArticle>> GetRelatedArticlesAsync(int newsArticleId, short categoryId);
        Task<NewsArticle?> DuplicateAsync(int id);
        Task<bool> ExistsByCreatedByIdAsync(short createdById);

        Task<IEnumerable<NewsArticle>> GetByCreatedByIdAsync(short createdById);


    }
}
