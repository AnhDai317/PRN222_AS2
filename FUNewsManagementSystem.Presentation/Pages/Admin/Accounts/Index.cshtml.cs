using FUNewsManagementSystem.BusinessLogic.Interfaces;
using FUNewsManagementSystem.DataAccess.Entities;
using FUNewsManagementSystem.Presentation.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;

namespace FUNewsManagementSystem.Presentation.Pages.Admin.Accounts
{
    public class IndexModel : PageModel
    {
        private readonly ISystemAccountService _accountService;
        private readonly ILogger<IndexModel> _logger;
        private readonly IHubContext<NotificationHub> _hubContext;

        public List<SystemAccount> Accounts { get; set; } = new();

        public IndexModel(ISystemAccountService accountService,
                          ILogger<IndexModel> logger,
                          IHubContext<NotificationHub> hubContext)
        {
            _accountService = accountService;
            _logger = logger;
            _hubContext = hubContext;
        }

        public async Task OnGetAsync()
        {
            Accounts = (await _accountService.GetAllAsync()).ToList();
        }

        // 🔥 SAVE - Add / Update
        public async Task<IActionResult> OnPostSaveAsync([FromBody] SystemAccount account)
        {
            try
            {
                if (account == null || string.IsNullOrWhiteSpace(account.AccountEmail))
                    return new JsonResult(new { success = false, message = "Invalid account data" });

                if (account.AccountId == 0)
                {
                    await _accountService.AddAsync(account);
                    await _hubContext.Clients.All.SendAsync("ReceiveNotification",
                        $"🆕 New account added: {account.AccountEmail}");
                }
                else
                {
                    await _accountService.UpdateAsync(account);
                    await _hubContext.Clients.All.SendAsync("ReceiveNotification",
                        $"✏️ Account updated: {account.AccountEmail}");
                }

                return new JsonResult(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving account");
                return new JsonResult(new { success = false, message = ex.Message });
            }
        }

        // 🔥 DELETE
        public async Task<IActionResult> OnPostDeleteAsync([FromBody] DeleteRequest request)
        {
            try
            {
                if (request?.Id == null || request.Id <= 0)
                    return new JsonResult(new { success = false, message = "Invalid account ID" });

                short id = request.Id;

                var canDelete = await _accountService.CanDeleteAsync(id);
                if (!canDelete)
                {
                    return new JsonResult(new
                    {
                        success = false,
                        message = "Cannot delete this account because it has created news articles"
                    });
                }

                await _accountService.DeleteAsync(id);

                await _hubContext.Clients.All.SendAsync("ReceiveNotification",
                    $"🗑️ Account ID {id} deleted by Admin");

                // ✅ Force logout all active sessions of this account
                await NotificationHub.ForceLogoutUser(_hubContext, id);

                return new JsonResult(new { success = true });
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Account not found: {Message}", ex.Message);
                return new JsonResult(new { success = false, message = "Account not found" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting account");
                return new JsonResult(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        // 🔥 CHANGE PASSWORD
        public async Task<IActionResult> OnPostChangePasswordAsync([FromBody] ChangePasswordRequest request)
        {
            try
            {
                if (request?.Id == null || request.Id <= 0)
                    return new JsonResult(new { success = false, message = "Invalid account ID" });

                if (string.IsNullOrWhiteSpace(request.NewPassword))
                    return new JsonResult(new { success = false, message = "New password cannot be empty" });

                var account = await _accountService.GetByIdAsync(request.Id);
                if (account == null)
                    return new JsonResult(new { success = false, message = "Account not found" });

                await _accountService.AdminChangePasswordAsync(request.Id, request.NewPassword);

                await _hubContext.Clients.All.SendAsync("ReceiveNotification",
                    $"🔐 Password changed for account: {account.AccountEmail}");

                return new JsonResult(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing password");
                return new JsonResult(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        // DTOs
        public class DeleteRequest
        {
            public short Id { get; set; }
        }

        public class ChangePasswordRequest
        {
            public short Id { get; set; }
            public string CurrentPassword { get; set; } = string.Empty;
            public string NewPassword { get; set; } = string.Empty;
        }
    }
}
