using Microsoft.AspNetCore.Identity;

namespace FUNewsManagementSystem.DataAccess.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string AccountName { get; set; }
        public int? AccountRole { get; set; } // 1 = Staff, 2 = Lecturer, Admin từ appsettings.json
    }
}