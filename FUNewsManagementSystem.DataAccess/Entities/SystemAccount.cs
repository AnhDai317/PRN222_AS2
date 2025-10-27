using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FUNewsManagementSystem.DataAccess.Entities
{
    public partial class SystemAccount
    {
        [Key]
        [Column("AccountID")]
        public short AccountId { get; set; }

        [StringLength(100)]
        public string? AccountName { get; set; }

        [Required]
        [StringLength(70)]
        public string AccountEmail { get; set; }

        [Required]
        [StringLength(70)]
        public string AccountPassword { get; set; }

        public int? AccountRole { get; set; }

        public virtual ICollection<NewsArticle> NewsArticles { get; set; } = new List<NewsArticle>();
    }
}