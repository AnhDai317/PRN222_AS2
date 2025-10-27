using FUNewsManagementSystem.BusinessLogic.Interfaces;
using FUNewsManagementSystem.DataAccess.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FUNewsManagementSystem.Presentation.Pages.Staff.NewsArticles
{
    public class DetailModel : PageModel
    {
        private readonly INewsArticleService _articleService;
        private readonly INewsTagService _newsTagService;
        private readonly ILogger<DetailModel> _logger;

        public NewsArticle? Article { get; set; }
        public List<NewsArticle> RelatedArticles { get; set; } = new();

        public DetailModel(INewsArticleService articleService, INewsTagService newsTagService, ILogger<DetailModel> logger)
        {
            _articleService = articleService;
            _newsTagService = newsTagService;
            _logger = logger;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            try
            {
                Article = await _articleService.GetByIdAsync(id);
                if (Article == null)
                    return Page();

                // ✅ Lấy các bài viết liên quan
                RelatedArticles = (await _articleService.GetRelatedArticlesAsync(
                    Article.NewsArticleId,
                    Article.CategoryId ?? 0
                )).ToList();

                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading article detail");
                return Page();
            }
        }
    }
}
