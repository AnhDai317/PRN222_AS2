using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FUNewsManagementSystem.DataAccess.Entities
{
    public partial class NewsArticle
    {
        [Key]
        [Column("NewsArticleID")]
        public int NewsArticleId { get; set; } // ✅ đổi từ string → int

        [StringLength(400)]
        public string? NewsTitle { get; set; }

        [Required]
        [StringLength(150)]
        public string Headline { get; set; }

        public DateTime? CreatedDate { get; set; }

        [StringLength(4000)]
        public string? NewsContent { get; set; }

        [StringLength(400)]
        public string? NewsSource { get; set; }

        [Column("CategoryID")]
        public short? CategoryId { get; set; }

        public bool? NewsStatus { get; set; }

        [Column("CreatedByID")]
        public short? CreatedById { get; set; }

        [Column("UpdatedByID")]
        public short? UpdatedById { get; set; }

        public DateTime? ModifiedDate { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public virtual Category? Category { get; set; }

        [ForeignKey(nameof(CreatedById))]
        public virtual SystemAccount? CreatedBy { get; set; }

        [ForeignKey(nameof(UpdatedById))]
        public virtual SystemAccount? UpdatedBy { get; set; }

        public virtual ICollection<NewsTag> NewsTags { get; set; } = new List<NewsTag>();
        public virtual ICollection<Tag> Tags { get; set; } = new List<Tag>();
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    }
}
