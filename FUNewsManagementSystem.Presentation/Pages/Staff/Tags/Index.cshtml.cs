using FUNewsManagementSystem.BusinessLogic.Interfaces;
using FUNewsManagementSystem.DataAccess.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FUNewsManagementSystem.Presentation.Pages.Staff.Tags
{
    [IgnoreAntiforgeryToken]
    public class IndexModel : PageModel
    {
        private readonly ITagService _tagService;
        private readonly ILogger<IndexModel> _logger;
        public List<Tag> Tags { get; set; } = new();

        public IndexModel(ITagService tagService, ILogger<IndexModel> logger)
        {
            _tagService = tagService;
            _logger = logger;
        }

        public async Task OnGetAsync()
        {
            Tags = (await _tagService.GetAllAsync()).ToList();
        }

        public async Task<IActionResult> OnPostSaveAsync([FromBody] Tag tag)
        {
            try
            {
                if (tag.TagId == 0)
                    await _tagService.AddAsync(tag);
                else
                    await _tagService.UpdateAsync(tag);

                return new JsonResult(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Save tag error");
                return new JsonResult(new { success = false, message = ex.Message });
            }
        }

        public async Task<IActionResult> OnPostDeleteAsync([FromBody] DeleteRequest req)
        {
            try
            {
                await _tagService.DeleteAsync(req.Id);
                return new JsonResult(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Delete tag error");
                return new JsonResult(new { success = false, message = ex.Message });
            }
        }

        public class DeleteRequest
        {
            public int Id { get; set; }
        }
    }
}
