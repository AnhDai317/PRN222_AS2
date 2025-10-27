using FUNewsManagementSystem.BusinessLogic.Interfaces;
using FUNewsManagementSystem.DataAccess.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FUNewsManagementSystem.Presentation.Pages.News
{
    public class DetailModel : PageModel
    {
        private readonly INewsArticleService _articleService;
        private readonly ILogger<DetailModel> _logger;

        public NewsArticle? Article { get; set; }
        public List<NewsArticle> RelatedArticles { get; set; } = new();

        public DetailModel(INewsArticleService articleService, ILogger<DetailModel> logger)
        {
            _articleService = articleService;
            _logger = logger;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            try
            {
                Article = await _articleService.GetByIdAsync(id);

                // Nếu bài viết không tồn tại hoặc chưa Active → ẩn đi
                if (Article == null || Article.NewsStatus != true)
                    return Page();

                RelatedArticles = (await _articleService.GetRelatedArticlesAsync(
                    Article.NewsArticleId,
                    Article.CategoryId ?? 0
                )).ToList();

                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading public article detail");
                return Page();
            }
        }
    }
}
