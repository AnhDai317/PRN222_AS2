using FUNewsManagementSystem.DataAccess.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FUNewsManagementSystem.DataAccess.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category> GetByIdAsync(short id);
        Task AddAsync(Category category);
        Task UpdateAsync(Category category);
        Task DeleteAsync(short id);
        Task<IEnumerable<Category>> SearchAsync(string keyword);
        Task<Category> GetByNameAndParentAsync(string name, short? parentCategoryId);
        Task<int> GetCountByCategoryIdAsync(short categoryId);
    }
}