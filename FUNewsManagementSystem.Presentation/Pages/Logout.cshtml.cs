using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

namespace FUNewsManagementSystem.Presentation.Pages
{
    public class LogoutModel : PageModel
    {
        public IActionResult OnGet()
        {
            // ✅ Xóa session
            HttpContext.Session.Clear();

            // ✅ Điều hướng về Login
            return RedirectToPage("/Login");
        }
    }
}
