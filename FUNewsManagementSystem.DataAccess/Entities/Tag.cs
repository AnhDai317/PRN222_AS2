using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FUNewsManagementSystem.DataAccess.Entities
{
    public partial class Tag
    {
        [Key]
        [Column("TagID")]
        public int TagId { get; set; }

        [StringLength(50)] // NULL được phép trong SQL
        public string? TagName { get; set; }

        [StringLength(400)] // NULL được phép trong SQL
        public string? Note { get; set; }

        public virtual ICollection<NewsTag> NewsTags { get; set; } = new List<NewsTag>();
        public virtual ICollection<NewsArticle> NewsArticles { get; set; } = new List<NewsArticle>();
    }
}