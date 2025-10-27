using FUNewsManagementSystem.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FUNewsManagementSystem.BusinessLogic.Interfaces
{
    public interface INewsArticleService
    {
        Task<IEnumerable<NewsArticle>> GetAllAsync();
        Task<NewsArticle> GetByIdAsync(int id);
        Task AddAsync(NewsArticle article);
        Task UpdateAsync(NewsArticle article);
        Task DeleteAsync(int id);
        Task<IEnumerable<NewsArticle>> SearchAsync(string keyword, short? categoryId, int? status, DateTime? startDate, DateTime? endDate);
        Task<IEnumerable<NewsArticle>> GetRelatedArticlesAsync(int newsArticleId, short categoryId);
        Task<NewsArticle> DuplicateAsync(int id);
        Task<ReportModel> GenerateReportAsync(DateTime? startDate, DateTime? endDate);
        Task<IEnumerable<NewsArticle>> GetHistoryByStaffAsync(short staffId);

    }

    public class ReportModel
    {
        public List<ArticleGroupByCategory> ByCategory { get; set; }
        public List<ArticleGroupByAuthor> ByAuthor { get; set; }
        public List<ArticleGroupByStatus> ByStatus { get; set; }
        public int TotalActive { get; set; }
        public int TotalInactive { get; set; }
    }

    public class ArticleGroupByCategory
    {
        public short CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int ArticleCount { get; set; }
    }

    public class ArticleGroupByAuthor
    {
        public short AuthorId { get; set; }
        public string AuthorName { get; set; }
        public int ArticleCount { get; set; }
    }

    public class ArticleGroupByStatus
    {
        public bool Status { get; set; }
        public string StatusName { get; set; }
        public int ArticleCount { get; set; }
    }

}