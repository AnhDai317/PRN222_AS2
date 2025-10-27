using FUNewsManagementSystem.DataAccess.Entities;
using FUNewsManagementSystem.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FUNewsManagementSystem.DataAccess.Repositories.Implementations
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly FUNewsManagementDbContext _context;
        private readonly ILogger<CategoryRepository> _logger;

        public CategoryRepository(FUNewsManagementDbContext context, ILogger<CategoryRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // Get all categories (no tracking, include parent, include article count via projection)
        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            _logger.LogDebug("GetAllAsync - fetching categories with article counts");
            var list = await _context.Categories
                .AsNoTracking()
                .Include(c => c.ParentCategory)
                .Select(c => new Category
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    CategoryDescription = c.CategoryDescription,
                    ParentCategoryId = c.ParentCategoryId,
                    IsActive = c.IsActive,
                    // ArticleCount will be populated in service (or via separate query). set 0 here as default.
                    ArticleCount = _context.NewsArticles.Count(a => a.CategoryId == c.CategoryId)
                })
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            return list;
        }

        public async Task<Category?> GetByIdAsync(short id)
        {
            _logger.LogDebug("GetByIdAsync {Id}", id);
            return await _context.Categories
                .AsNoTracking()
                .Include(c => c.ParentCategory)
                .FirstOrDefaultAsync(c => c.CategoryId == id);
        }

        public async Task<Category?> GetByNameAndParentAsync(string name, short? parentCategoryId)
        {
            _logger.LogDebug("GetByNameAndParentAsync name={Name} parent={Parent}", name, parentCategoryId);
            if (string.IsNullOrWhiteSpace(name)) return null;

            name = name.Trim();
            return await _context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CategoryName == name && c.ParentCategoryId == parentCategoryId);
        }

        // Add new category
        public async Task AddAsync(Category category)
        {
            if (category == null) throw new ArgumentNullException(nameof(category));
            _logger.LogInformation("AddAsync - {Name}", category.CategoryName);

            category.CategoryName = category.CategoryName?.Trim();
            category.CategoryDescription = category.CategoryDescription?.Trim();

            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
        }

        // Update existing category (clear change tracker to avoid tracking conflicts)
        public async Task UpdateAsync(Category category)
        {
            if (category == null) throw new ArgumentNullException(nameof(category));
            if (category.CategoryId <= 0) throw new ArgumentException("Invalid category id.", nameof(category));

            _logger.LogInformation("UpdateAsync - {Id}", category.CategoryId);

            // Clear any tracked entities to avoid InvalidOperationException
            _context.ChangeTracker.Clear();

            // Attach and mark modified (only changed properties will be updated by EF Core if configured)
            var existing = new Category { CategoryId = category.CategoryId };
            _context.Categories.Attach(existing);

            existing.CategoryName = category.CategoryName?.Trim();
            existing.CategoryDescription = category.CategoryDescription?.Trim();
            existing.ParentCategoryId = category.ParentCategoryId;
            existing.IsActive = category.IsActive;

            _context.Entry(existing).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }

        // Delete (ExecuteDeleteAsync for single SQL query if supported)
        public async Task DeleteAsync(short id)
        {
            _logger.LogInformation("DeleteAsync - {Id}", id);

            var rows = await _context.Categories
                .Where(c => c.CategoryId == id)
                .ExecuteDeleteAsync();

            if (rows == 0)
            {
                _logger.LogWarning("DeleteAsync - not found {Id}", id);
                throw new KeyNotFoundException($"Category with ID {id} not found");
            }
        }

        // Toggle IsActive
        public async Task ToggleStatusAsync(short id)
        {
            _logger.LogInformation("ToggleStatusAsync - {Id}", id);
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == id);
            if (category == null) throw new KeyNotFoundException($"Category {id} not found");

            category.IsActive = !(category.IsActive ?? true);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Category>> SearchAsync(string keyword)
        {
            _logger.LogDebug("SearchAsync keyword={Keyword}", keyword);
            var q = _context.Categories.AsNoTracking().Include(c => c.ParentCategory).AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();
                q = q.Where(c => c.CategoryName.Contains(keyword) || c.CategoryDescription.Contains(keyword));
            }

            return await q.OrderBy(c => c.CategoryName).ToListAsync();
        }

        public async Task<int> GetCountByCategoryIdAsync(short categoryId)
        {
            return await _context.NewsArticles.AsNoTracking().CountAsync(a => a.CategoryId == categoryId);
        }

        public async Task<bool> CanDeleteAsync(short id)
        {
            // cannot delete if has articles or has child categories
            var hasArticles = await _context.NewsArticles.AsNoTracking().AnyAsync(a => a.CategoryId == id);
            var hasChildren = await _context.Categories.AsNoTracking().AnyAsync(c => c.ParentCategoryId == id);
            return !(hasArticles || hasChildren);
        }
    }
}
