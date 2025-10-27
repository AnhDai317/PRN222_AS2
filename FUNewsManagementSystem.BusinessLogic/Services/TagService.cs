using FUNewsManagementSystem.BusinessLogic.Interfaces;
using FUNewsManagementSystem.DataAccess.Entities;
using FUNewsManagementSystem.DataAccess.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq; // Đảm bảo có dòng này
using System.Threading.Tasks;

namespace FUNewsManagementSystem.BusinessLogic.Services
{
    public class TagService : ITagService
    {
        private readonly ITagRepository _tagRepository;

        public TagService(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository ?? throw new ArgumentNullException(nameof(tagRepository));
        }

        public async Task<IEnumerable<Tag>> GetAllAsync()
        {
            return await _tagRepository.GetAllAsync();
        }

        public async Task<Tag> GetByIdAsync(int id)
        {
            return await _tagRepository.GetByIdAsync(id);
        }

        public async Task AddAsync(Tag tag)
        {
            if (string.IsNullOrWhiteSpace(tag.TagName))
                throw new ArgumentException("Tag name is required.");
            // Sử dụng await để lấy IEnumerable trước khi gọi Any
            var existingTags = await _tagRepository.GetAllAsync();
            if (existingTags.Any(t => t.TagName == tag.TagName))
                throw new ArgumentException("Tag name already exists.");
            await _tagRepository.AddAsync(tag);
        }

        public async Task UpdateAsync(Tag tag)
        {
            if (tag == null || tag.TagId <= 0)
                throw new ArgumentException("Invalid tag.");
            await _tagRepository.UpdateAsync(tag);
        }

        public async Task DeleteAsync(int id)
        {
            if (!await _tagRepository.CanDeleteAsync(id))
                throw new InvalidOperationException("Cannot delete tag with associated articles.");
            await _tagRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<Tag>> SearchAsync(string keyword)
        {
            return await _tagRepository.SearchAsync(keyword);
        }

        public async Task<bool> CanDeleteAsync(int id)
        {
            return await _tagRepository.CanDeleteAsync(id);
        }
    }
}