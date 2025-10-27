using FUNewsManagementSystem.BusinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using FUNewsManagementSystem.Presentation.Hubs;

// ✅ alias để tránh trùng namespace
using CategoryEntity = FUNewsManagementSystem.DataAccess.Entities.Category;

namespace FUNewsManagementSystem.Presentation.Pages.Staff.Categories
{
    [IgnoreAntiforgeryToken]
    public class IndexModel : PageModel
    {
        private readonly ICategoryService _categoryService;
        private readonly ILogger<IndexModel> _logger;
        private readonly IHubContext<NotificationHub> _hubContext;

        // ✅ Fix lỗi "Category is a namespace..."
        public List<CategoryEntity> Categories { get; set; } = new();
        public string LoggedInEmail { get; set; } = string.Empty;

        public IndexModel(
            ICategoryService categoryService,
            ILogger<IndexModel> logger,
            IHubContext<NotificationHub> hubContext)
        {
            _categoryService = categoryService;
            _logger = logger;
            _hubContext = hubContext;
        }

        // ✅ LOAD danh mục
        public async Task<IActionResult> OnGetAsync()
        {
            var accountId = HttpContext.Session.GetInt32("AccountId");
            var email = HttpContext.Session.GetString("AccountEmail");

            if (accountId == null || string.IsNullOrEmpty(email))
                return RedirectToPage("/Login");

            LoggedInEmail = email;

            try
            {
                Categories = (await _categoryService.GetAllAsync()).ToList();

                // Đếm số bài viết trong mỗi category
                foreach (var cat in Categories)
                {
                    cat.ArticleCount = await _categoryService.GetArticleCountByCategoryAsync(cat.CategoryId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading categories");
                Categories = new();
            }

            return Page();
        }

        // ✅ ADD / EDIT
        public async Task<IActionResult> OnPostSaveAsync([FromBody] CategoryDto dto)
        {
            if (dto == null)
                return new JsonResult(new { success = false, message = "Invalid data" });

            try
            {
                var category = new CategoryEntity
                {
                    CategoryId = dto.CategoryId,
                    CategoryName = dto.CategoryName.Trim(),
                    CategoryDescription = dto.CategoryDescription.Trim(),
                    ParentCategoryId = dto.ParentCategoryId > 0 ? dto.ParentCategoryId : null,
                    IsActive = dto.IsActive
                };

                if (category.CategoryId == 0)
                {
                    await _categoryService.AddAsync(category);

                    // 🔔 Broadcast realtime đến tất cả Staff
                    await NotificationHub.BroadcastCategoryChangedAsync(
                        _hubContext,
                        "added",
                        new { category.CategoryId, category.CategoryName });
                }
                else
                {
                    await _categoryService.UpdateAsync(category);

                    await NotificationHub.BroadcastCategoryChangedAsync(
                        _hubContext,
                        "updated",
                        new { category.CategoryId, category.CategoryName });
                }

                return new JsonResult(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving category");
                return new JsonResult(new { success = false, message = ex.Message });
            }
        }

        // ✅ DELETE
        public async Task<IActionResult> OnPostDeleteAsync([FromBody] DeleteRequest req)
        {
            if (req == null || req.Id <= 0)
                return new JsonResult(new { success = false, message = "Invalid category ID" });

            try
            {
                bool canDelete = await _categoryService.CanDeleteAsync(req.Id);
                if (!canDelete)
                    return new JsonResult(new
                    {
                        success = false,
                        message = "❌ Cannot delete: Category in use or has child categories."
                    });

                await _categoryService.DeleteAsync(req.Id);

                // 🔔 Broadcast đến tất cả Staff
                await NotificationHub.BroadcastCategoryChangedAsync(
                    _hubContext,
                    "deleted",
                    new { Id = req.Id });

                return new JsonResult(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting category");
                return new JsonResult(new { success = false, message = ex.Message });
            }
        }

        // ✅ TOGGLE ACTIVE/INACTIVE
        public async Task<IActionResult> OnPostToggleAsync([FromBody] ToggleRequest req)
        {
            if (req == null || req.Id <= 0)
                return new JsonResult(new { success = false, message = "Invalid category ID" });

            try
            {
                await _categoryService.ToggleActiveAsync(req.Id);

                // 🔔 Broadcast đến tất cả Staff
                await NotificationHub.BroadcastCategoryChangedAsync(
                    _hubContext,
                    "toggled",
                    new { Id = req.Id });

                return new JsonResult(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling category");
                return new JsonResult(new { success = false, message = ex.Message });
            }
        }

        // ✅ DTOs
        public class CategoryDto
        {
            public short CategoryId { get; set; }
            public string CategoryName { get; set; } = string.Empty;
            public string CategoryDescription { get; set; } = string.Empty;
            public short? ParentCategoryId { get; set; }
            public bool IsActive { get; set; } = true;
        }

        public class DeleteRequest { public short Id { get; set; } }
        public class ToggleRequest { public short Id { get; set; } }
    }
}
