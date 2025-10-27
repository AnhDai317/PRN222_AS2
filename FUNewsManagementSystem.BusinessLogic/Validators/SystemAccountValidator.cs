using FUNewsManagementSystem.DataAccess.Entities;
using System.Text.RegularExpressions;

namespace FUNewsManagementSystem.BusinessLogic.Validators
{
    public class SystemAccountValidator
    {
        public void ValidateAccountForAdd(SystemAccount account, SystemAccount existingAccountByEmail)
        {
            if (account == null)
                throw new ArgumentException("Tài khoản không hợp lệ.");

            if (string.IsNullOrWhiteSpace(account.AccountName))
                throw new ArgumentException("Tên tài khoản là bắt buộc.");

            if (string.IsNullOrWhiteSpace(account.AccountEmail))
                throw new ArgumentException("Email là bắt buộc.");

            if (!IsValidEmail(account.AccountEmail))
                throw new ArgumentException("Email không hợp lệ.");

            if (existingAccountByEmail != null)
                throw new ArgumentException("Email đã tồn tại.");

            if (string.IsNullOrWhiteSpace(account.AccountPassword))
                throw new ArgumentException("Mật khẩu là bắt buộc.");

            if (!IsValidPassword(account.AccountPassword))
                throw new ArgumentException("Mật khẩu phải có ít nhất 8 ký tự, bao gồm chữ cái, số và ký tự đặc biệt.");

            if (!account.AccountRole.HasValue ||
                (account.AccountRole != 0 && account.AccountRole != 1 && account.AccountRole != 2))
                throw new ArgumentException("Vai trò không hợp lệ. Chỉ chấp nhận Admin (0), Staff (1) hoặc Lecturer (2).");
        }

        public void ValidateAccountForUpdate(SystemAccount account, SystemAccount existingAccountByEmail)
        {
            if (account == null || account.AccountId <= 0)
                throw new ArgumentException("Tài khoản không hợp lệ.");

            if (string.IsNullOrWhiteSpace(account.AccountName))
                throw new ArgumentException("Tên tài khoản là bắt buộc.");

            if (string.IsNullOrWhiteSpace(account.AccountEmail))
                throw new ArgumentException("Email là bắt buộc.");

            if (!IsValidEmail(account.AccountEmail))
                throw new ArgumentException("Email không hợp lệ.");

            if (existingAccountByEmail != null && existingAccountByEmail.AccountId != account.AccountId)
                throw new ArgumentException("Email đã được sử dụng bởi tài khoản khác.");

            if (!account.AccountRole.HasValue ||
                (account.AccountRole != 0 && account.AccountRole != 1 && account.AccountRole != 2))
                throw new ArgumentException("Vai trò không hợp lệ. Chỉ chấp nhận Admin (0), Staff (1) hoặc Lecturer (2).");
        }

        public void ValidatePasswordChange(string currentPassword, string newPassword, string storedPassword)
        {
            if (string.IsNullOrWhiteSpace(currentPassword))
                throw new ArgumentException("Mật khẩu hiện tại là bắt buộc.");

            if (currentPassword != storedPassword)
                throw new ArgumentException("Mật khẩu hiện tại không đúng.");

            if (string.IsNullOrWhiteSpace(newPassword))
                throw new ArgumentException("Mật khẩu mới là bắt buộc.");

            if (!IsValidPassword(newPassword))
                throw new ArgumentException("Mật khẩu mới phải có ít nhất 8 ký tự, bao gồm chữ cái, số và ký tự đặc biệt.");
        }

        private bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        private bool IsValidPassword(string password)
        {
            return Regex.IsMatch(password, @"^(?=.*[A-Za-z])(?=.*\d)(?=.*[@$!%*#?&])[A-Za-z\d@$!%*#?&]{8,}$");
        }
    }
}
