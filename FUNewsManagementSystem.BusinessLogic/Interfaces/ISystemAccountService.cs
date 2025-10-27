using FUNewsManagementSystem.DataAccess.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FUNewsManagementSystem.BusinessLogic.Interfaces
{
    public interface ISystemAccountService
    {
        Task<IEnumerable<SystemAccount>> GetAllAsync();
        Task<SystemAccount> GetByIdAsync(short id);
        Task<SystemAccount> GetByEmailAsync(string email);
        Task AddAsync(SystemAccount account);
        Task UpdateAsync(SystemAccount account);
        Task DeleteAsync(short id);
        Task<IEnumerable<SystemAccount>> SearchAsync(string keyword, int? role);
        Task<bool> CanDeleteAsync(short id);
        Task ChangePasswordAsync(short id, string currentPassword, string newPassword);
        Task AdminChangePasswordAsync(short accountId, string newPassword);

        // 🔥 THÊM METHOD MỚI
        Task<bool> VerifyPasswordAsync(short accountId, string password);
    }
}