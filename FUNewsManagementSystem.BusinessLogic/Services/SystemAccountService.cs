using FUNewsManagementSystem.DataAccess.Entities;
using FUNewsManagementSystem.DataAccess.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FUNewsManagementSystem.BusinessLogic.Interfaces;
using FUNewsManagementSystem.BusinessLogic.Validators;

namespace FUNewsManagementSystem.BusinessLogic.Services
{
    public class SystemAccountService : ISystemAccountService
    {
        private readonly ISystemAccountRepository _systemAccountRepository;
        private readonly INewsArticleRepository _newsArticleRepository;
        private readonly SystemAccountValidator _validator;

        public SystemAccountService(
            ISystemAccountRepository systemAccountRepository,
            INewsArticleRepository newsArticleRepository)
        {
            _systemAccountRepository = systemAccountRepository ?? throw new ArgumentNullException(nameof(systemAccountRepository));
            _newsArticleRepository = newsArticleRepository ?? throw new ArgumentNullException(nameof(newsArticleRepository));
            _validator = new SystemAccountValidator();
        }

        public async Task<IEnumerable<SystemAccount>> GetAllAsync()
        {
            return await _systemAccountRepository.GetAllAsync();
        }

        public async Task<SystemAccount> GetByIdAsync(short id)
        {
            return await _systemAccountRepository.GetByIdAsync(id);
        }

        public async Task<SystemAccount> GetByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email không được để trống.");
            return await _systemAccountRepository.GetByEmailAsync(email);
        }

        public async Task AddAsync(SystemAccount account)
        {
            if (account == null)
                throw new ArgumentNullException(nameof(account));

            var existingAccount = await _systemAccountRepository.GetByEmailAsync(account.AccountEmail);
            _validator.ValidateAccountForAdd(account, existingAccount);

            await _systemAccountRepository.AddAsync(account);
        }

        public async Task UpdateAsync(SystemAccount account)
        {
            if (account == null)
                throw new ArgumentNullException(nameof(account));

            var existingAccount = await _systemAccountRepository.GetByIdAsync(account.AccountId);
            if (existingAccount == null)
                return;

            if (!string.Equals(existingAccount.AccountEmail, account.AccountEmail, StringComparison.OrdinalIgnoreCase))
            {
                var emailExists = await _systemAccountRepository.GetByEmailAsync(account.AccountEmail);
                if (emailExists != null && emailExists.AccountId != account.AccountId)
                    throw new ArgumentException("Email đã được sử dụng bởi tài khoản khác.");
            }

            existingAccount.AccountName = account.AccountName?.Trim();
            existingAccount.AccountEmail = account.AccountEmail?.Trim();
            existingAccount.AccountRole = account.AccountRole ?? 0;

            await _systemAccountRepository.UpdateAsync(existingAccount);
        }

        public async Task DeleteAsync(short id)
        {
            bool hasArticles = await _newsArticleRepository.ExistsByCreatedByIdAsync(id);
            if (hasArticles)
            {
                throw new Exception("❌ This account cannot be deleted because it has created news articles.");
            }

            try
            {
                await _systemAccountRepository.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                throw new Exception("⚠️ Failed to delete account. It may be referenced by other records. Details: " + ex.Message);
            }
        }

        public async Task<bool> CanDeleteAsync(short id)
        {
            bool hasArticles = await _newsArticleRepository.ExistsByCreatedByIdAsync(id);
            return !hasArticles;
        }

        public async Task<IEnumerable<SystemAccount>> SearchAsync(string keyword, int? role)
        {
            return await _systemAccountRepository.SearchAsync(keyword, role);
        }

        public async Task ChangePasswordAsync(short id, string currentPassword, string newPassword)
        {
            var account = await _systemAccountRepository.GetByIdAsync(id);
            if (account == null)
                throw new ArgumentException("Tài khoản không tồn tại.");

            if (account.AccountPassword != currentPassword)
                throw new ArgumentException("Mật khẩu hiện tại không đúng.");

            if (string.IsNullOrWhiteSpace(newPassword))
                throw new ArgumentException("Mật khẩu mới không được để trống.");

            if (newPassword.Length < 6)
                throw new ArgumentException("Mật khẩu mới phải có ít nhất 6 ký tự.");

            if (currentPassword == newPassword)
                throw new ArgumentException("Mật khẩu mới phải khác mật khẩu hiện tại.");

            account.AccountPassword = newPassword;
            await _systemAccountRepository.UpdateAsync(account);
        }

        public async Task AdminChangePasswordAsync(short accountId, string newPassword)
        {
            var account = await _systemAccountRepository.GetByIdAsync(accountId);
            if (account == null)
                throw new ArgumentException("Tài khoản không tồn tại.");

            if (string.IsNullOrWhiteSpace(newPassword))
                throw new ArgumentException("Mật khẩu mới không được để trống.");

            if (newPassword.Length < 6)
                throw new ArgumentException("Mật khẩu mới phải có ít nhất 6 ký tự.");

            account.AccountPassword = newPassword;
            await _systemAccountRepository.UpdateAsync(account);
        }

        // 🔥 THÊM METHOD MỚI - Verify password
        public async Task<bool> VerifyPasswordAsync(short accountId, string password)
        {
            var account = await _systemAccountRepository.GetByIdAsync(accountId);
            if (account == null)
                return false;

            // So sánh password (plain text)
            // 🔐 LƯU Ý: Trong production nên dùng BCrypt.Net.BCrypt.Verify()
            return account.AccountPassword == password;
        }
    }
}