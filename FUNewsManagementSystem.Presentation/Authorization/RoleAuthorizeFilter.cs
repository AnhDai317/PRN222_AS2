using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Linq;
using System.Threading.Tasks;
using FUNewsManagementSystem.BusinessLogic.Interfaces;

namespace FUNewsManagementSystem.Presentation.Authorization
{
    public class RoleAuthorizeFilter : IAsyncAuthorizationFilter
    {
        private readonly int[] _allowedRoles;
        private readonly ISystemAccountService _systemAccountService;

        public RoleAuthorizeFilter(int[] allowedRoles, ISystemAccountService systemAccountService)
        {
            _allowedRoles = allowedRoles ?? throw new ArgumentNullException(nameof(allowedRoles));
            _systemAccountService = systemAccountService ?? throw new ArgumentNullException(nameof(systemAccountService));
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            // Lấy email người dùng từ session
            var userEmail = context.HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail))
            {
                context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl = context.HttpContext.Request.Path });
                return;
            }

            // Lấy thông tin tài khoản
            var account = await _systemAccountService.GetByEmailAsync(userEmail);
            if (account == null)
            {
                context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl = context.HttpContext.Request.Path });
                return;
            }

            // Kiểm tra xem vai trò của người dùng có trong danh sách vai trò được phép
            if (!account.AccountRole.HasValue || !_allowedRoles.Contains(account.AccountRole.Value))
            {
                context.Result = new ForbidResult();
                return;
            }
        }
    }
}