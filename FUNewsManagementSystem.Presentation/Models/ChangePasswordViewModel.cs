namespace FUNewsManagementSystem.Presentation.Models
{
    public class ChangePasswordViewModel
    {
        public short AccountId { get; set; }

        // Hiển thị email (chỉ để show, không dùng để đổi)
        public string? AccountEmail { get; set; }

        // Mật khẩu hiện tại
        public string? CurrentPassword { get; set; }

        // Mật khẩu mới
        public string NewPassword { get; set; }

        // Xác nhận mật khẩu mới
        public string ConfirmPassword { get; set; }
    }
}
