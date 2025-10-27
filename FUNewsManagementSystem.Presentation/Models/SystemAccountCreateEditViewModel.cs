using System.ComponentModel.DataAnnotations;

namespace FUNewsManagementSystem.Presentation.Models
{
    public class SystemAccountCreateEditViewModel
    {
        public short AccountId { get; set; }

        [Required(ErrorMessage = "Tên tài khoản là bắt buộc")]
        public string AccountName { get; set; }

        [Required(ErrorMessage = "Email là bắt buộc")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        public string AccountEmail { get; set; }

        // Xóa [Required] để không bắt buộc trong Edit
        public string AccountPassword { get; set; }

        public int? AccountRole { get; set; }
    }
}