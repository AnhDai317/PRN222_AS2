using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FUNewsManagementSystem.DataAccess.Entities
{
    [Table("Comment")]
    public class Comment
    {
        [Key]
        [Column("CommentID")] // ✅ khớp với cột trong SQL
        public int Id { get; set; }

        [ForeignKey("Article")]
        [Column("ArticleID")]
        public int ArticleId { get; set; }
        public virtual NewsArticle? Article { get; set; }

        [Required, StringLength(100)]
        [Column("AuthorName")]
        public string AuthorName { get; set; } = string.Empty;

        [Required, StringLength(1000)]
        [Column("Content")] // ✅ khớp với DB
        public string Content { get; set; } = string.Empty;

        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
