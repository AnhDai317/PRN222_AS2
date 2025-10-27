using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FUNewsManagementSystem.DataAccess.Entities
{
    public partial class Category
    {
        [Key]
        [Column("CategoryID")]
        public short CategoryId { get; set; }

        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; }

        [Required]
        [StringLength(250)]
        [Column("CategoryDesciption")] // Ánh xạ đúng cột trong SQL
        public string CategoryDescription { get; set; }

        [Column("ParentCategoryID")]
        public short? ParentCategoryId { get; set; }

        public bool? IsActive { get; set; }

        [ForeignKey(nameof(ParentCategoryId))]
        public virtual Category? ParentCategory { get; set; }

        public virtual ICollection<Category> InverseParentCategory { get; set; } = new List<Category>();
        public virtual ICollection<NewsArticle> NewsArticles { get; set; } = new List<NewsArticle>();

        [NotMapped]
        public int ArticleCount { get; set; }
    }
}