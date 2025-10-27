using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FUNewsManagementSystem.DataAccess.Entities
{
    public class NewsTag
    {
        [Key, Column("NewsArticleID", Order = 0)]
        public int NewsArticleID { get; set; } // ✅ đổi từ string → int

        [Key, Column("TagID", Order = 1)]
        public int TagID { get; set; }

        [ForeignKey("NewsArticleID")]
        public NewsArticle NewsArticle { get; set; }

        [ForeignKey("TagID")]
        public Tag Tag { get; set; }

    }
}
