using FUNewsManagementSystem.BusinessLogic.Interfaces;
using FUNewsManagementSystem.DataAccess.Entities;
using FUNewsManagementSystem.Presentation.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace FUNewsManagementSystem.Presentation.Pages.Admin.Comments
{
    [IgnoreAntiforgeryToken]
    public class IndexModel : PageModel
    {
        private readonly ICommentService _commentService;
        private readonly IHubContext<CommentHub> _commentHub;
        private readonly IHubContext<NotificationHub> _notifyHub;
        private readonly ILogger<IndexModel> _logger;

        public List<Comment> Comments { get; set; } = new();

        public IndexModel(ICommentService commentService,
                          IHubContext<CommentHub> commentHub,
                          IHubContext<NotificationHub> notifyHub,
                          ILogger<IndexModel> logger)
        {
            _commentService = commentService;
            _commentHub = commentHub;
            _notifyHub = notifyHub;
            _logger = logger;
        }

        public async Task OnGetAsync()
        {
            Comments = (await _commentService.GetAllAsync()).ToList();
        }

        // 🔥 DELETE COMMENT
        public async Task<IActionResult> OnPostDeleteAsync([FromBody] DeleteRequest req)
        {
            try
            {
                if (req == null || req.Id <= 0)
                    return new JsonResult(new { success = false, message = "Invalid comment ID" });

                var comment = await _commentService.GetByIdAsync(req.Id);
                if (comment == null)
                    return new JsonResult(new { success = false, message = "Comment not found" });

                await _commentService.DeleteAsync(req.Id);

                // 🔔 1️⃣ Gửi thông báo đến tất cả người trong bài viết đó
                await _commentHub.Clients.Group($"Article_{comment.ArticleId}")
                    .SendAsync("CommentDeleted", $"⚠️ Comment by {comment.AuthorName} was removed by Admin.");

                // 🔔 2️⃣ Gửi đến tác giả (nếu đang online)
                await NotificationHub.BroadcastCommentEventAsync(_notifyHub, "deleted", new
                {
                    author = comment.AuthorName,
                    articleId = comment.ArticleId
                });

                _logger.LogInformation("🗑️ Admin deleted comment {Id} by {Author}", req.Id, comment.AuthorName);

                return new JsonResult(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting comment");
                return new JsonResult(new { success = false, message = "Error: " + ex.Message });
            }
        }

        public class DeleteRequest
        {
            public int Id { get; set; }
        }
    }
}
