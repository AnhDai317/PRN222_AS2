using Microsoft.EntityFrameworkCore;
using FUNewsManagementSystem.DataAccess.Entities;

namespace FUNewsManagementSystem.DataAccess
{
    public partial class FUNewsManagementDbContext : DbContext
    {
        public FUNewsManagementDbContext(DbContextOptions<FUNewsManagementDbContext> options)
            : base(options)
        {
        }

        // 🔹 DbSets
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<NewsArticle> NewsArticles { get; set; }
        public virtual DbSet<NewsTag> NewsTags { get; set; }
        public virtual DbSet<SystemAccount> SystemAccounts { get; set; }
        public virtual DbSet<Tag> Tags { get; set; }
        public virtual DbSet<Comment> Comments { get; set; } // ✅ NEW

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // --- Category ---
            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("Category");
                entity.HasKey(e => e.CategoryId);
                entity.Property(e => e.CategoryId)
                      .HasColumnName("CategoryID")
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.CategoryName)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(e => e.CategoryDescription)
                      .IsRequired()
                      .HasMaxLength(250)
                      .HasColumnName("CategoryDesciption");

                entity.Property(e => e.ParentCategoryId).HasColumnName("ParentCategoryID");
                entity.Property(e => e.IsActive).HasColumnName("IsActive");

                entity.HasOne(d => d.ParentCategory)
                      .WithMany(p => p.InverseParentCategory)
                      .HasForeignKey(d => d.ParentCategoryId)
                      .HasConstraintName("FK_Category_Category")
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // --- NewsArticle ---
            modelBuilder.Entity<NewsArticle>(entity =>
            {
                entity.ToTable("NewsArticle");
                entity.HasKey(e => e.NewsArticleId);
                entity.Property(e => e.NewsArticleId)
                      .HasColumnName("NewsArticleID")
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.NewsTitle).HasMaxLength(400);
                entity.Property(e => e.Headline).IsRequired().HasMaxLength(150);
                entity.Property(e => e.CreatedDate).HasColumnType("datetime");
                entity.Property(e => e.NewsContent).HasMaxLength(4000);
                entity.Property(e => e.NewsSource).HasMaxLength(400);
                entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
                entity.Property(e => e.NewsStatus).HasColumnName("NewsStatus");
                entity.Property(e => e.CreatedById).HasColumnName("CreatedByID");
                entity.Property(e => e.UpdatedById).HasColumnName("UpdatedByID");
                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.Category)
                      .WithMany(p => p.NewsArticles)
                      .HasForeignKey(d => d.CategoryId)
                      .HasConstraintName("FK_NewsArticle_Category")
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.CreatedBy)
                      .WithMany(p => p.NewsArticles)
                      .HasForeignKey(d => d.CreatedById)
                      .HasConstraintName("FK_NewsArticle_SystemAccount_CreatedBy")
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.UpdatedBy)
                      .WithMany()
                      .HasForeignKey(d => d.UpdatedById)
                      .HasConstraintName("FK_NewsArticle_SystemAccount_UpdatedBy")
                      .OnDelete(DeleteBehavior.SetNull);

                // Many-to-many NewsTag
                entity.HasMany(d => d.Tags)
                      .WithMany(p => p.NewsArticles)
                      .UsingEntity<NewsTag>(
                          r => r.HasOne(t => t.Tag)
                                .WithMany()
                                .HasForeignKey(nt => nt.TagID)
                                .HasConstraintName("FK_NewsTag_Tag")
                                .OnDelete(DeleteBehavior.Restrict),
                          l => l.HasOne(na => na.NewsArticle)
                                .WithMany()
                                .HasForeignKey(nt => nt.NewsArticleID)
                                .HasConstraintName("FK_NewsTag_NewsArticle")
                                .OnDelete(DeleteBehavior.Cascade),
                          j =>
                          {
                              j.ToTable("NewsTag");
                              j.HasKey(nt => new { nt.NewsArticleID, nt.TagID });
                              j.Property(nt => nt.NewsArticleID).HasColumnName("NewsArticleID");
                              j.Property(nt => nt.TagID).HasColumnName("TagID");
                          });
            });

            // --- NewsTag ---
            modelBuilder.Entity<NewsTag>(entity =>
            {
                entity.ToTable("NewsTag");
                entity.HasKey(nt => new { nt.NewsArticleID, nt.TagID });

                entity.Property(e => e.NewsArticleID).HasColumnName("NewsArticleID");
                entity.Property(e => e.TagID).HasColumnName("TagID");

                entity.HasOne(nt => nt.NewsArticle)
                      .WithMany(na => na.NewsTags)
                      .HasForeignKey(nt => nt.NewsArticleID)
                      .HasConstraintName("FK_NewsTag_NewsArticle")
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(nt => nt.Tag)
                      .WithMany(t => t.NewsTags)
                      .HasForeignKey(nt => nt.TagID)
                      .HasConstraintName("FK_NewsTag_Tag")
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // --- SystemAccount ---
            modelBuilder.Entity<SystemAccount>(entity =>
            {
                entity.ToTable("SystemAccount");
                entity.HasKey(e => e.AccountId);
                entity.Property(e => e.AccountId)
                      .HasColumnName("AccountID")
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.AccountEmail).HasMaxLength(70).IsRequired();
                entity.Property(e => e.AccountName).HasMaxLength(100);
                entity.Property(e => e.AccountRole).HasColumnName("AccountRole");
                entity.Property(e => e.AccountPassword).HasMaxLength(100).IsRequired();
            });

            // --- Tag ---
            modelBuilder.Entity<Tag>(entity =>
            {
                entity.ToTable("Tag");
                entity.HasKey(e => e.TagId);
                entity.Property(e => e.TagId)
                      .HasColumnName("TagID")
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.TagName).HasMaxLength(50);
                entity.Property(e => e.Note).HasMaxLength(400);
            });

            // --- Comment (NEW) ---
            modelBuilder.Entity<Comment>(entity =>
            {
                entity.ToTable("Comment");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                      .HasColumnName("CommentID")
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.ArticleId)
                      .HasColumnName("ArticleID");

                entity.Property(e => e.AuthorName)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(e => e.Content)
                      .IsRequired()
                      .HasMaxLength(1000);

                entity.Property(e => e.CreatedAt)
                      .HasColumnType("datetime");

                entity.HasOne(e => e.Article)
                      .WithMany(a => a.Comments)
                      .HasForeignKey(e => e.ArticleId)
                      .HasConstraintName("FK_Comment_NewsArticle")
                      .OnDelete(DeleteBehavior.Cascade);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
