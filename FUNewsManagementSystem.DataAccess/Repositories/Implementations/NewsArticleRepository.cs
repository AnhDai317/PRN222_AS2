using FUNewsManagementSystem.DataAccess.Entities;
using FUNewsManagementSystem.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FUNewsManagementSystem.DataAccess.Repositories
{
    public class NewsArticleRepository : INewsArticleRepository
    {
        private readonly FUNewsManagementDbContext _context;

        public NewsArticleRepository(FUNewsManagementDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        // ✅ Lấy tất cả bài viết (include Category, CreatedBy, UpdatedBy)
        public async Task<IEnumerable<NewsArticle>> GetAllAsync()
        {
            return await _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.UpdatedBy)
                .OrderByDescending(n => n.CreatedDate)
                .ToListAsync();
        }

        // ✅ Lấy bài viết theo ID
        public async Task<NewsArticle?> GetByIdAsync(int id)
        {
            return await _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.UpdatedBy)
                .Include(n => n.NewsTags)
                .FirstOrDefaultAsync(n => n.NewsArticleId == id);
        }

        // ✅ Thêm bài viết mới
        public async Task AddAsync(NewsArticle article)
        {
            if (article == null)
                throw new ArgumentNullException(nameof(article));

            await _context.NewsArticles.AddAsync(article);
            await _context.SaveChangesAsync();
        }

        // ✅ Cập nhật bài viết
        public async Task UpdateAsync(NewsArticle article)
        {
            if (article == null)
                throw new ArgumentNullException(nameof(article));

            _context.ChangeTracker.Clear(); // tránh lỗi tracking
            _context.NewsArticles.Update(article);
            await _context.SaveChangesAsync();
        }

        // ✅ Xóa bài viết
        public async Task DeleteAsync(int id)
        {
            var article = await GetByIdAsync(id);
            if (article != null)
            {
                _context.NewsArticles.Remove(article);
                await _context.SaveChangesAsync();
            }
        }

        // ✅ Tìm kiếm bài viết
        public async Task<IEnumerable<NewsArticle>> SearchAsync(
            string keyword,
            short? categoryId,
            int? status,
            DateTime? startDate,
            DateTime? endDate)
        {
            var query = _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.UpdatedBy)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(n =>
                    n.NewsTitle.Contains(keyword) ||
                    n.Headline.Contains(keyword) ||
                    (n.CreatedBy != null && n.CreatedBy.AccountName.Contains(keyword)) ||
                    (n.Category != null && n.Category.CategoryName.Contains(keyword)));
            }

            if (categoryId.HasValue)
                query = query.Where(n => n.CategoryId == categoryId.Value);

            if (status.HasValue)
                query = query.Where(n => n.NewsStatus == (status.Value == 1));

            if (startDate.HasValue)
                query = query.Where(n => n.CreatedDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(n => n.CreatedDate <= endDate.Value);

            return await query
                .OrderByDescending(n => n.CreatedDate)
                .ToListAsync();
        }

        // ✅ Lấy bài viết liên quan (cùng category hoặc có tag chung)
        public async Task<IEnumerable<NewsArticle>> GetRelatedArticlesAsync(int newsArticleId, short categoryId)
        {
            var query = _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.NewsTags)
                    .ThenInclude(nt => nt.Tag)
                .Where(n => n.NewsStatus == true &&
                            n.NewsArticleId != newsArticleId &&
                            (n.CategoryId == categoryId ||
                             _context.NewsTags.Any(nt1 => nt1.NewsArticleID == newsArticleId &&
                                 _context.NewsTags.Any(nt2 =>
                                     nt2.TagID == nt1.TagID &&
                                     nt2.NewsArticleID == n.NewsArticleId))));

            return await query
                .OrderByDescending(n => n.CreatedDate)
                .Take(3)
                .ToListAsync();
        }


        // ✅ Sao chép bài viết
        public async Task<NewsArticle?> DuplicateAsync(int id)
        {
            var original = await GetByIdAsync(id);
            if (original == null)
                return null;

            var duplicate = new NewsArticle
            {
                NewsTitle = original.NewsTitle + " (Copy)",
                Headline = original.Headline,
                NewsContent = original.NewsContent,
                NewsSource = original.NewsSource,
                CategoryId = original.CategoryId,
                NewsStatus = false, // copy để ở trạng thái nháp
                CreatedById = original.CreatedById,
                CreatedDate = DateTime.Now
            };

            await _context.NewsArticles.AddAsync(duplicate);
            await _context.SaveChangesAsync();

            // ✅ Sao chép tag
            var originalTags = await _context.NewsTags
                .Where(nt => nt.NewsArticleID == id)
                .ToListAsync();

            foreach (var tag in originalTags)
            {
                _context.NewsTags.Add(new NewsTag
                {
                    NewsArticleID = duplicate.NewsArticleId,
                    TagID = tag.TagID
                });
            }

            await _context.SaveChangesAsync();
            return duplicate;
        }

        // ✅ Đếm số bài viết theo Category
        public async Task<int> GetCountByCategoryIdAsync(short categoryId)
        {
            return await _context.NewsArticles.CountAsync(a => a.CategoryId == categoryId);
        }

        // ✅ Kiểm tra có bài viết của người tạo hay không
        public async Task<bool> ExistsByCreatedByIdAsync(short createdById)
        {
            return await _context.NewsArticles.AnyAsync(n => n.CreatedById == createdById);
        }

        // ✅ Lấy danh sách bài viết theo người tạo
        public async Task<IEnumerable<NewsArticle>> GetByCreatedByIdAsync(short createdById)
        {
            return await _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Where(n => n.CreatedById == createdById)
                .OrderByDescending(n => n.CreatedDate)
                .ToListAsync();
        }
    }
}
