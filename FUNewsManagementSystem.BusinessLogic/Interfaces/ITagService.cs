using System.Collections.Generic;
using System.Threading.Tasks;
using FUNewsManagementSystem.DataAccess.Entities;

namespace FUNewsManagementSystem.BusinessLogic.Interfaces
{
    public interface ITagService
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