using FUNewsManagementSystem.BusinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FUNewsManagementSystem.Presentation.Pages.Admin.Dashboard
{
    public class IndexModel : PageModel
    {
        private readonly INewsArticleService _articleService;
        private readonly ISystemAccountService _accountService;
        private readonly ICategoryService _categoryService;
        private readonly ICommentService _commentService;

        public int ArticleCount { get; set; }
        public int AccountCount { get; set; }
        public int CategoryCount { get; set; }
        public int CommentCount { get; set; }

        public IndexModel(
            INewsArticleService articleService,
            ISystemAccountService accountService,
            ICategoryService categoryService,
            ICommentService commentService)
        {
            _articleService = articleService;
            _accountService = accountService;
            _categoryService = categoryService;
            _commentService = commentService;
        }

        public async Task OnGetAsync()
        {
            ArticleCount = (await _articleService.GetAllAsync()).Count();
            AccountCount = (await _accountService.GetAllAsync()).Count();
            CategoryCount = (await _categoryService.GetAllAsync()).Count();
            CommentCount = (await _commentService.GetAllAsync()).Count();
        }
    }
}
