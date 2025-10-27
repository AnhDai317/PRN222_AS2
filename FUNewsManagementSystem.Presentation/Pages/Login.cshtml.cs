using FUNewsManagementSystem.BusinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace FUNewsManagementSystem.Presentation.Pages
{
    [IgnoreAntiforgeryToken]
    public class LoginModel : PageModel
    {
        private readonly ISystemAccountService _accountService;
        private readonly ILogger<LoginModel> _logger;

        public LoginModel(ISystemAccountService accountService, ILogger<LoginModel> logger)
        {
            _accountService = accountService;
            _logger = logger;
        }

        [BindProperty] public string Email { get; set; } = string.Empty;
        [BindProperty] public string Password { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;

        public void OnGet()
        {
            // Xóa session cũ (nếu reload login)
            HttpContext.Session.Clear();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
                {
                    ErrorMessage = "Please enter both Email and Password.";
                    return Page();
                }

                var account = await _accountService.GetByEmailAsync(Email.Trim());
                if (account == null || account.AccountPassword != Password)
                {
                    ErrorMessage = "Invalid email or password.";
                    return Page();
                }

                // ✅ Xóa session cũ
                HttpContext.Session.Clear();

                // ✅ Lưu session mới
                HttpContext.Session.SetInt32("AccountId", account.AccountId);
                HttpContext.Session.SetString("AccountName", account.AccountName ?? "");
                HttpContext.Session.SetString("AccountEmail", account.AccountEmail ?? "");
                HttpContext.Session.SetInt32("AccountRole", account.AccountRole ?? 0);

                // ✅ Gán tên role (để SignalR nhận biết)
                string roleName = account.AccountRole switch
                {
                    0 => "Admin",
                    1 => "Staff",
                    2 => "Lecturer",
                    _ => "Unknown"
                };
                HttpContext.Session.SetString("AccountRoleName", roleName);

                _logger.LogInformation("✅ Login successful: {Email}, Role={Role}", account.AccountEmail, roleName);

                // ✅ Điều hướng theo role
                return account.AccountRole switch
                {
                    0 => RedirectToPage("/Admin/Accounts/Index"),   // Admin
                    1 => RedirectToPage("/Staff/Category/Index"), // Staff
                    2 => RedirectToPage("/Lecturer/Articles/Index"),// Lecturer
                    _ => RedirectToPage("/Index")
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "🔥 Login failed for {Email}", Email);
                ErrorMessage = "Login failed. Please try again later.";
                return Page();
            }
        }
    }
}
