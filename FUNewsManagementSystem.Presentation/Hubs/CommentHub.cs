using FUNewsManagementSystem.BusinessLogic.Interfaces;
using FUNewsManagementSystem.DataAccess.Entities;
using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;

namespace FUNewsManagementSystem.Presentation.Hubs
{
    public class CommentHub : Hub
    {
        private readonly ICommentService _commentService;

        public CommentHub(ICommentService commentService)
        {
            _commentService = commentService;
        }

        // Khi user kết nối tới 1 bài báo cụ thể
        public override async Task OnConnectedAsync()
        {
            var http = Context.GetHttpContext();
            int.TryParse(http?.Request.Query["articleId"], out int articleId);
            string userName = http?.Request.Query.ContainsKey("user") == true
                ? http.Request.Query["user"].ToString()
                : "Anonymous";

            if (articleId > 0)
            {
                string groupName = $"Article_{articleId}";
                await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
                Console.WriteLine($"💬 {userName} joined {groupName}");

                // 🧩 Gửi lại toàn bộ comment cũ trong DB cho người vừa vào
                var comments = await _commentService.GetByArticleIdAsync(articleId);
                await Clients.Caller.SendAsync("LoadOldComments", comments.Select(c => new
                {
                    author = c.AuthorName,
                    msg = c.Content, // ✅ đúng theo DB của bạn
                    time = c.CreatedAt.ToString("HH:mm") ?? ""
                }));

                // Thông báo join
                await Clients.Group(groupName)
                    .SendAsync("UserJoined", userName);
            }

            await base.OnConnectedAsync();
        }

        // Gửi bình luận mới (lưu DB + realtime)
        public async Task SendComment(int articleId, string author, string message, DateTime time)
        {
            // 🧩 Lưu comment vào DB
            var comment = new Comment
            {
                ArticleId = articleId,
                AuthorName = author,
                Content = message, // ✅ khớp với DB
                CreatedAt = time
            };
            await _commentService.AddAsync(comment);

            // 🔊 Broadcast đến tất cả user đang xem bài viết này
            string groupName = $"Article_{articleId}";
            Console.WriteLine($"💬 [{groupName}] {author}: {message}");

            await Clients.Group(groupName)
                .SendAsync("ReceiveComment", author, message, time.ToString("HH:mm"));
        }

        // Khi Admin xoá comment
        public async Task NotifyCommentDeleted(string author)
        {
            await Clients.User(author)
                .SendAsync("CommentDeleted", "Your comment was removed by Admin due to inappropriate content.");
        }
    }
}
