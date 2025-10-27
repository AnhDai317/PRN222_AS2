using FUNewsManagementSystem.DataAccess.Entities;
using FUNewsManagementSystem.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FUNewsManagementSystem.DataAccess.Repositories.Implementations
{
    public class TagRepository : ITagRepository
    {
        private readonly FUNewsManagementDbContext _context;

        public TagRepository(FUNewsManagementDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<IEnumerable<Tag>> GetAllAsync()
        {
            return await _context.Tags.ToListAsync();
        }

        public async Task<Tag> GetByIdAsync(int id)
        {
            return await _context.Tags
                .Include(t => t.NewsTags)
                    .ThenInclude(nt => nt.NewsArticle)
                        .ThenInclude(na => na.Category)
                .FirstOrDefaultAsync(t => t.TagId == id);
        }

        public async Task AddAsync(Tag tag)
        {
            await _context.Tags.AddAsync(tag);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Tag tag)
        {
            _context.Tags.Update(tag);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var tag = await _context.Tags.FindAsync(id);
            if (tag != null)
            {
                _context.Tags.Remove(tag);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Tag>> SearchAsync(string keyword)
        {
            return await _context.Tags
                .Where(t => t.TagName.Contains(keyword))
                .ToListAsync();
        }

        public async Task<bool> CanDeleteAsync(int id)
        {
            return !await _context.NewsTags.AnyAsync(nt => nt.TagID == id);
        }
    }
}