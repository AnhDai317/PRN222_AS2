using FUNewsManagementSystem.BusinessLogic.Interfaces;
using FUNewsManagementSystem.DataAccess.Entities;
using FUNewsManagementSystem.DataAccess.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FUNewsManagementSystem.BusinessLogic.Services
{
    public class NewsTagService : INewsTagService
    {
        private readonly INewsTagRepository _newsTagRepository;

        public NewsTagService(INewsTagRepository newsTagRepository)
        {
            _newsTagRepository = newsTagRepository ?? throw new ArgumentNullException(nameof(newsTagRepository));
        }

        public async Task<IEnumerable<NewsTag>> GetTagsByArticleIdAsync(int newsArticleId)
        {
            if (newsArticleId <= 0)
                throw new ArgumentException("ID bài viết không hợp lệ.");

            return await _newsTagRepository.GetTagsByArticleIdAsync(newsArticleId);
        }

        public async Task AddAsync(NewsTag newsTag)
        {
            if (newsTag == null)
                throw new ArgumentNullException(nameof(newsTag));

            await _newsTagRepository.AddAsync(newsTag);
        }

        public async Task DeleteAsync(int newsArticleId, int tagId)
        {
            if (newsArticleId <= 0 || tagId <= 0)
                throw new ArgumentException("ID bài viết hoặc Tag không hợp lệ.");

            await _newsTagRepository.DeleteAsync(newsArticleId, tagId);
        }

        public async Task DeleteByArticleIdAsync(int newsArticleId)
        {
            if (newsArticleId <= 0)
                throw new ArgumentException("ID bài viết không hợp lệ.");

            await _newsTagRepository.DeleteByArticleIdAsync(newsArticleId);
        }

        // ✅ Thêm mới: thêm danh sách tag vào bài viết
        public async Task AddTagsToArticleAsync(int articleId, List<int> tagIds)
        {
            if (articleId <= 0)
                throw new ArgumentException("ID bài viết không hợp lệ.");

            if (tagIds == null || tagIds.Count == 0)
                return; // không có tag nào thì thôi

            foreach (var tagId in tagIds)
            {
                var newsTag = new NewsTag
                {
                    NewsArticleID = articleId,
                    TagID = tagId
                };
                await _newsTagRepository.AddAsync(newsTag);
            }
        }
    }
}
