using System.Collections.Generic;
using System.Threading.Tasks;
using FUNewsManagementSystem.DataAccess.Entities;

namespace FUNewsManagementSystem.BusinessLogic.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category> GetByIdAsync(short id);
        Task AddAsync(Category category);
        Task UpdateAsync(Category category);
        Task DeleteAsync(short id);
        Task<IEnumerable<Category>> SearchAsync(string keyword);
        Task<bool> CanDeleteAsync(short id);
        Task<int> GetArticleCountByCategoryAsync(short id);
        Task ToggleActiveAsync(short id); // Thêm để toggle IsActive
    }
}