using FUNewsManagementSystem.DataAccess.Entities;
using System.Collections.Generic;

namespace FUNewsManagementSystem.Presentation.Models
{
    public class NewsArticleEditViewModel
    {
        public NewsArticle Article { get; set; } = new NewsArticle();
        public List<Tag> AllTags { get; set; } = new List<Tag>();
        public List<int>? SelectedTagIds { get; set; }
    }
}
