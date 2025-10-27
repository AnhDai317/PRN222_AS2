using FUNewsManagementSystem.BusinessLogic.Interfaces;
using FUNewsManagementSystem.DataAccess.Entities;
using FUNewsManagementSystem.DataAccess.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FUNewsManagementSystem.BusinessLogic.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly INewsArticleRepository _newsArticleRepository;

        public CategoryService(ICategoryRepository categoryRepository, INewsArticleRepository newsArticleRepository)
        {
            _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
            _newsArticleRepository = newsArticleRepository ?? throw new ArgumentNullException(nameof(newsArticleRepository));
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            try
            {
                var categories = await _categoryRepository.GetAllAsync();
                return categories ?? new List<Category>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lấy danh sách danh mục: {ex.Message}");
                return new List<Category>();
            }
        }

        public async Task<Category> GetByIdAsync(short id)
        {
            if (id <= 0)
                throw new ArgumentException("ID danh mục không hợp lệ.");

            try
            {
                var category = await _categoryRepository.GetByIdAsync(id);
                if (category == null)
                    throw new InvalidOperationException("Danh mục không tồn tại.");
                return category;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lấy danh mục ID {id}: {ex.Message}");
                throw;
            }
        }

        public async Task AddAsync(Category category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category));
            if (string.IsNullOrWhiteSpace(category.CategoryName))
                throw new ArgumentException("Tên danh mục là bắt buộc.");
            if (string.IsNullOrWhiteSpace(category.CategoryDescription))
                throw new ArgumentException("Mô tả danh mục là bắt buộc.");

            try
            {
                var existingCategory = await _categoryRepository.GetByNameAndParentAsync(category.CategoryName, category.ParentCategoryId);
                if (existingCategory != null)
                    throw new InvalidOperationException("Đã tồn tại danh mục với tên này dưới danh mục cha này.");

                await _categoryRepository.AddAsync(category);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi thêm danh mục {category.CategoryName}: {ex.Message}");
                throw;
            }
        }

        public async Task UpdateAsync(Category category)
        {
            if (category == null || category.CategoryId <= 0)
                throw new ArgumentException("Danh mục không hợp lệ.");
            if (string.IsNullOrWhiteSpace(category.CategoryName))
                throw new ArgumentException("Tên danh mục là bắt buộc.");
            if (string.IsNullOrWhiteSpace(category.CategoryDescription))
                throw new ArgumentException("Mô tả danh mục là bắt buộc.");

            try
            {
                var articleCount = await _newsArticleRepository.GetCountByCategoryIdAsync(category.CategoryId);
                if (articleCount > 0)
                {
                    var originalCategory = await _categoryRepository.GetByIdAsync(category.CategoryId);
                    if (originalCategory?.ParentCategoryId != category.ParentCategoryId)
                        throw new InvalidOperationException("Không thể thay đổi danh mục cha vì danh mục này đang được sử dụng trong các bài viết.");
                }

                var existingCategory = await _categoryRepository.GetByNameAndParentAsync(category.CategoryName, category.ParentCategoryId);
                if (existingCategory != null && existingCategory.CategoryId != category.CategoryId)
                    throw new InvalidOperationException("Đã tồn tại danh mục với tên này dưới danh mục cha này.");

                await _categoryRepository.UpdateAsync(category);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi cập nhật danh mục ID {category.CategoryId}: {ex.Message}");
                throw;
            }
        }

        public async Task DeleteAsync(short id)
        {
            if (id <= 0)
                throw new ArgumentException("ID danh mục không hợp lệ.");

            try
            {
                var category = await _categoryRepository.GetByIdAsync(id);
                if (category == null)
                    throw new InvalidOperationException("Danh mục không tồn tại.");

                var articleCount = await _newsArticleRepository.GetCountByCategoryIdAsync(id);
                if (articleCount > 0)
                    throw new InvalidOperationException($"Không thể xóa danh mục vì nó đang được liên kết với {articleCount} bài viết.");

                await _categoryRepository.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi xóa danh mục ID {id}: {ex.Message}");
                throw new InvalidOperationException($"Không thể xóa danh mục: {ex.Message}", ex);
            }
        }

        public async Task<IEnumerable<Category>> SearchAsync(string keyword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))
                    return await GetAllAsync();
                return await _categoryRepository.SearchAsync(keyword);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi tìm kiếm danh mục với từ khóa '{keyword}': {ex.Message}");
                return new List<Category>();
            }
        }

        public async Task<bool> CanDeleteAsync(short id)
        {
            if (id <= 0)
                return false;

            try
            {
                return await _newsArticleRepository.GetCountByCategoryIdAsync(id) == 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi kiểm tra xóa danh mục ID {id}: {ex.Message}");
                return false;
            }
        }

        public async Task<int> GetArticleCountByCategoryAsync(short categoryId)
        {
            if (categoryId <= 0)
                return 0;

            try
            {
                return await _newsArticleRepository.GetCountByCategoryIdAsync(categoryId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi đếm bài viết cho danh mục ID {categoryId}: {ex.Message}");
                return 0;
            }
        }

        public async Task ToggleActiveAsync(short id)
        {
            if (id <= 0)
                throw new ArgumentException("ID danh mục không hợp lệ.");

            try
            {
                var category = await _categoryRepository.GetByIdAsync(id);
                if (category == null)
                    throw new InvalidOperationException("Danh mục không tồn tại.");

                category.IsActive = !category.IsActive;
                await _categoryRepository.UpdateAsync(category);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi đổi trạng thái danh mục ID {id}: {ex.Message}");
                throw;
            }
        }
    }
}