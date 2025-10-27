using FUNewsManagementSystem.DataAccess;
using FUNewsManagementSystem.DataAccess.Entities;
using FUNewsManagementSystem.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FUNewsManagementSystem.BusinessLogic.Interfaces;

namespace FUNewsManagementSystem.BusinessLogic.Services
{
    public class NewsArticleService : INewsArticleService
    {
        private readonly INewsArticleRepository _newsArticleRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ISystemAccountRepository _systemAccountRepository;
        private readonly FUNewsManagementDbContext _context;

        public NewsArticleService(
            INewsArticleRepository newsArticleRepository,
            ICategoryRepository categoryRepository,
            ISystemAccountRepository systemAccountRepository,
            FUNewsManagementDbContext context)
        {
            _newsArticleRepository = newsArticleRepository ?? throw new ArgumentNullException(nameof(newsArticleRepository));
            _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
            _systemAccountRepository = systemAccountRepository ?? throw new ArgumentNullException(nameof(systemAccountRepository));
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<IEnumerable<NewsArticle>> GetAllAsync()
        {
            // ✅ Include thêm thông tin người sửa cuối cùng (UpdatedBy)
            var articles = await _context.NewsArticles
                .Include(a => a.Category)
                .Include(a => a.UpdatedBy)
                .ToListAsync();

            return articles ?? new List<NewsArticle>();
        }

        public async Task<NewsArticle> GetByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID bài viết không hợp lệ.");

            var article = await _context.NewsArticles
                .Include(a => a.Category)
                .Include(a => a.CreatedBy)
                .Include(a => a.UpdatedBy) // ✅ Include luôn người sửa cuối cùng
                .FirstOrDefaultAsync(a => a.NewsArticleId == id);

            if (article == null)
                throw new InvalidOperationException("Bài viết không tồn tại.");

            return article;
        }

        public async Task AddAsync(NewsArticle article)
        {
            if (article == null)
                throw new ArgumentNullException(nameof(article));

            if (string.IsNullOrWhiteSpace(article.NewsTitle))
                throw new ArgumentException("Tiêu đề bài viết là bắt buộc.");

            if (string.IsNullOrWhiteSpace(article.Headline))
                throw new ArgumentException("Tiêu đề phụ là bắt buộc.");

            if (string.IsNullOrWhiteSpace(article.NewsContent))
                throw new ArgumentException("Nội dung bài viết là bắt buộc.");

            article.CreatedDate = DateTime.Now;
            await _newsArticleRepository.AddAsync(article);
        }

        public async Task UpdateAsync(NewsArticle article)
        {
            if (article == null || article.NewsArticleId <= 0)
                throw new ArgumentException("Bài viết không hợp lệ.");

            if (string.IsNullOrWhiteSpace(article.NewsTitle))
                throw new ArgumentException("Tiêu đề bài viết là bắt buộc.");

            if (string.IsNullOrWhiteSpace(article.Headline))
                throw new ArgumentException("Tiêu đề phụ là bắt buộc.");

            if (string.IsNullOrWhiteSpace(article.NewsContent))
                throw new ArgumentException("Nội dung bài viết là bắt buộc.");

            // ✅ Cập nhật thời gian và người sửa cuối
            article.ModifiedDate = DateTime.Now;

            // 🔹 Nếu UpdatedByID chưa được gán (từ Controller), ta giữ nguyên giá trị cũ
            var existing = await _context.NewsArticles
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.NewsArticleId == article.NewsArticleId);

            if (existing != null && article.UpdatedById == null)
                article.UpdatedById = existing.UpdatedById;

            await _newsArticleRepository.UpdateAsync(article);
        }

        public async Task DeleteAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID bài viết không hợp lệ.");

            var article = await _newsArticleRepository.GetByIdAsync(id);
            if (article == null)
                throw new InvalidOperationException("Bài viết không tồn tại.");

            await _newsArticleRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<NewsArticle>> SearchAsync(string keyword, short? categoryId, int? status, DateTime? startDate, DateTime? endDate)
        {
            return await _newsArticleRepository.SearchAsync(keyword, categoryId, status, startDate, endDate);
        }

        // ✅ Related News Recommendation
        public async Task<IEnumerable<NewsArticle>> GetRelatedArticlesAsync(int currentArticleId, short currentCategoryId)
        {
            if (currentArticleId <= 0)
                throw new ArgumentException("ID bài viết không hợp lệ.");

            // Lấy tất cả TagID của bài hiện tại
            var currentTagIds = await _context.NewsTags
                .Where(nt => nt.NewsArticleID == currentArticleId)
                .Select(nt => nt.TagID)
                .ToListAsync();

            // Query bài liên quan: cùng category hoặc share tag, active, không lấy chính bài đang xem
            var relatedArticles = await _context.NewsArticles
                .Where(n => n.NewsStatus == true
                            && n.NewsArticleId != currentArticleId
                            && (n.CategoryId == currentCategoryId
                                || n.NewsTags.Any(nt => currentTagIds.Contains(nt.TagID))))
                .OrderByDescending(n => n.CreatedDate)
                .Take(3)
                .ToListAsync();

            return relatedArticles;
        }

        public async Task<NewsArticle> DuplicateAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID bài viết không hợp lệ.");

            var duplicate = await _newsArticleRepository.DuplicateAsync(id);
            if (duplicate == null)
                throw new InvalidOperationException("Bài viết không tồn tại.");

            return duplicate;
        }

        public async Task<ReportModel> GenerateReportAsync(DateTime? startDate, DateTime? endDate)
        {
            var query = _context.NewsArticles
                .Include(a => a.Category)
                .Include(a => a.CreatedBy)
                .Include(a => a.UpdatedBy) // ✅ Include người sửa cuối
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(a => a.CreatedDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(a => a.CreatedDate <= endDate.Value);

            var filteredArticles = await query.ToListAsync();

            var report = new ReportModel
            {
                ByCategory = filteredArticles
                    .GroupBy(a => a.CategoryId)
                    .Select(g => new ArticleGroupByCategory
                    {
                        CategoryId = g.Key ?? 0,
                        CategoryName = g.First().Category?.CategoryName ?? "Không xác định",
                        ArticleCount = g.Count()
                    })
                    .OrderByDescending(g => g.ArticleCount)
                    .ToList(),

                ByAuthor = filteredArticles
                    .GroupBy(a => a.CreatedById)
                    .Select(g => new ArticleGroupByAuthor
                    {
                        AuthorId = g.Key ?? 0,
                        AuthorName = g.First().CreatedBy?.AccountName ?? "Không xác định",
                        ArticleCount = g.Count()
                    })
                    .OrderByDescending(g => g.ArticleCount)
                    .ToList(),

                ByStatus = filteredArticles
                    .GroupBy(a => a.NewsStatus)
                    .Select(g => new ArticleGroupByStatus
                    {
                        Status = g.Key ?? false,
                        StatusName = g.Key.HasValue ? (g.Key.Value ? "Công khai" : "Nháp") : "Không xác định",
                        ArticleCount = g.Count()
                    })
                    .OrderByDescending(g => g.ArticleCount)
                    .ToList(),

                TotalActive = filteredArticles.Count(a => a.NewsStatus == true),
                TotalInactive = filteredArticles.Count(a => a.NewsStatus == false)
            };

            return report;
        }
        public async Task<IEnumerable<NewsArticle>> GetHistoryByStaffAsync(short staffId)
        {
            if (staffId <= 0)
                throw new ArgumentException("ID nhân viên không hợp lệ.");

            return await _newsArticleRepository.GetByCreatedByIdAsync(staffId);
        }

    }
}
