using System.Collections.Generic;
using System.Threading.Tasks;
using FUNewsManagementSystem.DataAccess.Entities;

namespace FUNewsManagementSystem.DataAccess.Repositories.Interfaces
{
    public interface ITagRepository
    {
        Task<IEnumerable<Tag>> GetAllAsync();
        Task<Tag> GetByIdAsync(int id);
        Task AddAsync(Tag tag);
        Task UpdateAsync(Tag tag);
        Task DeleteAsync(int id);
        Task<IEnumerable<Tag>> SearchAsync(string keyword);
        Task<bool> CanDeleteAsync(int id);
    }
}