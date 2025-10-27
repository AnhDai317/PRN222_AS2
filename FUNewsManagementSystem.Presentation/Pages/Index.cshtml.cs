using FUNewsManagementSystem.BusinessLogic.Interfaces;
using FUNewsManagementSystem.DataAccess.Entities;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace FUNewsManagementSystem.Presentation.Pages
{
    public class IndexModel : PageModel
    {
        private readonly INewsArticleService _newsService;
        private readonly ILogger<IndexModel> _logger;

        public List<NewsArticle> ActiveArticles { get; set; } = new();

        public IndexModel(INewsArticleService newsService, ILogger<IndexModel> logger)
        {
            _newsService = newsService;
            _logger = logger;
        }

        public async Task OnGetAsync()
        {
            try
            {
                var all = await _newsService.GetAllAsync();
                ActiveArticles = all
                    .Where(a => a.NewsStatus == true)
                    .OrderByDescending(a => a.CreatedDate)
                    .Take(9)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading public news");
            }
        }
    }
}
