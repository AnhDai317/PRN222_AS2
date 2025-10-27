using System.Collections.Generic;
using System.Threading.Tasks;
using FUNewsManagementSystem.DataAccess.Entities;

namespace FUNewsManagementSystem.DataAccess.Repositories.Interfaces
{
    public interface ISystemAccountRepository
    {
        Task<IEnumerable<SystemAccount>> GetAllAsync();
        Task<SystemAccount> GetByIdAsync(short id);
        Task<SystemAccount> GetByEmailAsync(string email);
        Task AddAsync(SystemAccount account);
        Task UpdateAsync(SystemAccount account);
        Task DeleteAsync(short id);
        Task<IEnumerable<SystemAccount>> SearchAsync(string keyword, int? role);
        Task<bool> CanDeleteAsync(short id);
    }
}