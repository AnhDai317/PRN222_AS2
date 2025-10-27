using FUNewsManagementSystem.DataAccess.Entities;
using FUNewsManagementSystem.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FUNewsManagementSystem.DataAccess.Repositories.Implementations
{
    public class NewsTagRepository : INewsTagRepository
    {
        private readonly FUNewsManagementDbContext _context;

        public NewsTagRepository(FUNewsManagementDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<IEnumerable<NewsTag>> GetTagsByArticleIdAsync(int newsArticleId)
        {
            return await _context.NewsTags
                .Include(nt => nt.Tag)
                .Where(nt => nt.NewsArticleID == newsArticleId)
                .ToListAsync();
        }

        public async Task AddAsync(NewsTag newsTag)
        {
            await _context.NewsTags.AddAsync(newsTag);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int newsArticleId, int tagId)
        {
            var newsTag = await _context.NewsTags
                .FirstOrDefaultAsync(nt => nt.NewsArticleID == newsArticleId && nt.TagID == tagId);

            if (newsTag != null)
            {
                _context.NewsTags.Remove(newsTag);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteByArticleIdAsync(int newsArticleId)
        {
            var newsTags = await _context.NewsTags
                .Where(nt => nt.NewsArticleID == newsArticleId)
                .ToListAsync();

            _context.NewsTags.RemoveRange(newsTags);
            await _context.SaveChangesAsync();
        }

        public Task<IEnumerable<NewsTag>> GetTagsByArticleIdAsync(string newsArticleId)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(string newsArticleId, int tagId)
        {
            throw new NotImplementedException();
        }

        public Task DeleteByArticleIdAsync(string newsArticleId)
        {
            throw new NotImplementedException();
        }
    }
}
