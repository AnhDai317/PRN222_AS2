using FUNewsManagementSystem.BusinessLogic.Interfaces;
using FUNewsManagementSystem.DataAccess.Entities;
using FUNewsManagementSystem.Presentation.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace FUNewsManagementSystem.Presentation.Pages.Staff.NewsArticles
{
    [IgnoreAntiforgeryToken]
    public class IndexModel : PageModel
    {
        private readonly INewsArticleService _articleService;
        private readonly ICategoryService _categoryService;
        private readonly ITagService _tagService;
        private readonly INewsTagService _newsTagService;
        private readonly ILogger<IndexModel> _logger;
        private readonly IHubContext<NotificationHub> _hubContext; // ✅ SignalR

        public List<NewsArticle> Articles { get; set; } = new();
        public List<FUNewsManagementSystem.DataAccess.Entities.Category> Categories { get; set; } = new();
        public List<Tag> Tags { get; set; } = new();

        public IndexModel(
            INewsArticleService articleService,
            ICategoryService categoryService,
            ITagService tagService,
            INewsTagService newsTagService,
            ILogger<IndexModel> logger,
            IHubContext<NotificationHub> hubContext)
        {
            _articleService = articleService;
            _categoryService = categoryService;
            _tagService = tagService;
            _newsTagService = newsTagService;
            _logger = logger;
            _hubContext = hubContext;
        }

        // ✅ Load dữ liệu
        public async Task OnGetAsync()
        {
            Categories = (await _categoryService.GetAllAsync()).ToList();
            Tags = (await _tagService.GetAllAsync()).ToList();
            Articles = (await _articleService.GetAllAsync()).ToList();
        }

        // ✅ Add / Edit
        public async Task<IActionResult> OnPostSaveAsync([FromBody] ArticleSaveRequest req)
        {
            try
            {
                if (req == null)
                    return new JsonResult(new { success = false, message = "Invalid data" });

                var accountId = HttpContext.Session.GetInt32("AccountId");
                var author = HttpContext.Session.GetString("AccountName") ?? "Unknown";

                var article = new NewsArticle
                {
                    NewsArticleId = req.NewsArticleId,
                    NewsTitle = req.NewsTitle.Trim(),
                    Headline = req.Headline.Trim(),
                    NewsContent = req.NewsContent.Trim(),
                    CategoryId = req.CategoryId,
                    NewsStatus = req.NewsStatus,
                    CreatedById = (short?)accountId,
                    CreatedDate = DateTime.Now,
                    ModifiedDate = DateTime.Now,
                    UpdatedById = (short?)accountId
                };

                if (article.NewsArticleId == 0)
                {
                    await _articleService.AddAsync(article);
                    await _newsTagService.AddTagsToArticleAsync(article.NewsArticleId, req.TagIds);

                    // 🟢 Broadcast: bài mới
                    await _hubContext.Clients.All.SendAsync("ArticleEvent", "created", new
                    {
                        title = article.NewsTitle,
                        author = author
                    });
                }
                else
                {
                    await _articleService.UpdateAsync(article);
                    await _newsTagService.DeleteByArticleIdAsync(article.NewsArticleId);
                    await _newsTagService.AddTagsToArticleAsync(article.NewsArticleId, req.TagIds);

                    // 🟡 Broadcast: cập nhật bài
                    await _hubContext.Clients.All.SendAsync("ArticleEvent", "updated", new
                    {
                        title = article.NewsTitle
                    });
                }

                return new JsonResult(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Save article error");
                return new JsonResult(new { success = false, message = ex.Message });
            }
        }

        // ✅ Delete
        public async Task<IActionResult> OnPostDeleteAsync([FromBody] DeleteRequest req)
        {
            try
            {
                await _articleService.DeleteAsync(req.Id);

                // 🔴 Broadcast: xóa bài
                await _hubContext.Clients.All.SendAsync("ArticleEvent", "deleted", new
                {
                    id = req.Id
                });

                return new JsonResult(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Delete article error");
                return new JsonResult(new { success = false, message = ex.Message });
            }
        }

        // ✅ Request DTOs
        public class ArticleSaveRequest
        {
            public int NewsArticleId { get; set; }
            public string NewsTitle { get; set; } = "";
            public string Headline { get; set; } = "";
            public string NewsContent { get; set; } = "";
            public short CategoryId { get; set; }
            public bool NewsStatus { get; set; }
            public List<int> TagIds { get; set; } = new();
        }

        public class DeleteRequest
        {
            public int Id { get; set; }
        }
    }
}
