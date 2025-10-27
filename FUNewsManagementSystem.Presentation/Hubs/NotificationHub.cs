using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace FUNewsManagementSystem.Presentation.Hubs
{
    /// <summary>
    /// 4.5 - Centralized NotificationHub
    /// Handles all realtime connections, grouping, and system-wide broadcasts.
    /// </summary>
    public class NotificationHub : Hub
    {
        // 🔒 Lưu danh sách connectionId theo AccountId
        private static readonly ConcurrentDictionary<int, List<string>> _userConnections = new();

        // 🔒 Lưu role của từng Account (để broadcast theo group)
        private static readonly ConcurrentDictionary<int, string> _userRoles = new();

        public override async Task OnConnectedAsync()
        {
            var http = Context.GetHttpContext();
            var role = http?.Request.Query["role"].ToString();
            int.TryParse(http?.Request.Query["accountId"], out int accountId);

            Console.WriteLine($"🔌 [Connected] Conn={Context.ConnectionId}, Role={role}, Acc={accountId}");

            // 🧩 Thêm connection theo AccountId
            if (accountId > 0)
            {
                _userConnections.AddOrUpdate(accountId,
                    new List<string> { Context.ConnectionId },
                    (key, existing) =>
                    {
                        if (!existing.Contains(Context.ConnectionId))
                            existing.Add(Context.ConnectionId);
                        return existing;
                    });

                if (!string.IsNullOrEmpty(role))
                    _userRoles[accountId] = role;
            }

            // 🧩 Join group theo role
            if (!string.IsNullOrEmpty(role))
            {
                string groupName = GetGroupName(role);
                await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
                Console.WriteLine($"📢 Joined group: {groupName}");
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            // 🧩 Remove connection khỏi danh sách
            foreach (var kvp in _userConnections)
            {
                if (kvp.Value.Contains(Context.ConnectionId))
                {
                    kvp.Value.Remove(Context.ConnectionId);
                    if (kvp.Value.Count == 0)
                    {
                        _userConnections.TryRemove(kvp.Key, out _);
                        _userRoles.TryRemove(kvp.Key, out _);
                    }
                    break;
                }
            }

            Console.WriteLine($"❌ [Disconnected] {Context.ConnectionId}");
            await base.OnDisconnectedAsync(exception);
        }

        // 🧩 Xác định group từ Role
        private static string GetGroupName(string role)
        {
            return role.ToLower() switch
            {
                "admin" => "Group_Admin",
                "staff" => "Group_Staff",
                "lecturer" => "Group_Lecturer",
                _ => "Group_Unknown"
            };
        }

        // ================================
        // 🔔 SYSTEM-WIDE BROADCASTS
        // ================================

        // ✅ Gửi thông báo chung (tất cả user)
        public async Task BroadcastSystemMessage(string message)
        {
            await Clients.All.SendAsync("SystemNotification", message);
        }

        // ✅ Gửi riêng theo group
        public async Task BroadcastToGroup(string group, string message)
        {
            await Clients.Group(group).SendAsync("SystemNotification", message);
        }

        // ✅ Gửi riêng theo accountId
        public static async Task SendToAccountAsync(IHubContext<NotificationHub> hubContext, int accountId, string message)
        {
            if (_userConnections.TryGetValue(accountId, out var connections))
            {
                foreach (var conn in connections)
                {
                    await hubContext.Clients.Client(conn).SendAsync("SystemNotification", message);
                }
            }
        }

        // ✅ Gửi Force Logout
        public static async Task ForceLogoutUser(IHubContext<NotificationHub> hubContext, int accountId)
        {
            if (_userConnections.TryGetValue(accountId, out var connections))
            {
                foreach (var connId in connections)
                {
                    await hubContext.Clients.Client(connId)
                        .SendAsync("ForceLogout", "Your account has been logged out by Admin.");
                }

                _userConnections.TryRemove(accountId, out _);
                _userRoles.TryRemove(accountId, out _);
            }
        }

        // ================================
        // 📂 CATEGORY EVENTS (Group_Staff)
        // ================================
        public static async Task BroadcastCategoryChangedAsync(IHubContext<NotificationHub> hub, string action, object payload)
        {
            await hub.Clients.Group("Group_Staff").SendAsync("CategoryChanged", action, payload);
        }

        // ================================
        // 📰 NEWS ARTICLE EVENTS
        // ================================
        public static async Task BroadcastArticleEventAsync(IHubContext<NotificationHub> hub, string action, object payload)
        {
            // 👩‍💼 Staff + 👨‍🏫 Lecturer + 👑 Admin đều nhận
            await hub.Clients.Groups("Group_Staff", "Group_Lecturer", "Group_Admin")
                .SendAsync("ArticleEvent", action, payload);
        }

        // ================================
        // 💬 COMMENT EVENTS (Lecturer)
        // ================================
        public static async Task BroadcastCommentEventAsync(IHubContext<NotificationHub> hub, string action, object payload)
        {
            await hub.Clients.Group("Group_Lecturer").SendAsync("CommentEvent", action, payload);
        }

        // ================================
        // 👑 ADMIN DASHBOARD EVENTS
        // ================================
        public static async Task BroadcastAdminDashboardAsync(IHubContext<NotificationHub> hub, string type, object payload)
        {
            await hub.Clients.Group("Group_Admin").SendAsync("AdminDashboardEvent", type, payload);
        }
    }
}
