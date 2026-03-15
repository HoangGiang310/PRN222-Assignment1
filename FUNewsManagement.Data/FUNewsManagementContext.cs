using FUNewsManagement.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace FUNewsManagement.Data;

public class FUNewsManagementContext : DbContext
{
    public FUNewsManagementContext(DbContextOptions<FUNewsManagementContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<SystemAccount> SystemAccounts => Set<SystemAccount>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<NewsArticle> NewsArticles => Set<NewsArticle>();
    public DbSet<NewsTag> NewsTags => Set<NewsTag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId);

            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.CategoryName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.CategoryDesciption).IsRequired().HasMaxLength(250);
            entity.Property(e => e.ParentCategoryId).HasColumnName("ParentCategoryID");

            entity.HasOne(e => e.ParentCategory)
                .WithMany(e => e.ChildCategories)
                .HasForeignKey(e => e.ParentCategoryId)
                .HasConstraintName("FK_Category_Category");
        });

        modelBuilder.Entity<SystemAccount>(entity =>
        {
            entity.HasKey(e => e.AccountId);
            entity.Property(e => e.AccountId).HasColumnName("AccountID").ValueGeneratedNever();
            entity.Property(e => e.AccountName).HasMaxLength(100);
            entity.Property(e => e.AccountEmail).HasMaxLength(70);
            entity.Property(e => e.AccountPassword).HasMaxLength(70);
        });

        modelBuilder.Entity<Tag>(entity =>
        {
            entity.HasKey(e => e.TagId);
            entity.Property(e => e.TagId).HasColumnName("TagID").ValueGeneratedNever();
            entity.Property(e => e.TagName).HasMaxLength(50);
            entity.Property(e => e.Note).HasMaxLength(400);
        });

        modelBuilder.Entity<NewsArticle>(entity =>
        {
            entity.HasKey(e => e.NewsArticleId);
            entity.Property(e => e.NewsArticleId).HasColumnName("NewsArticleID").HasMaxLength(20);
            entity.Property(e => e.NewsTitle).HasMaxLength(400);
            entity.Property(e => e.Headline).IsRequired().HasMaxLength(150);
            entity.Property(e => e.NewsContent).HasMaxLength(4000);
            entity.Property(e => e.NewsSource).HasMaxLength(400);
            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.CreatedById).HasColumnName("CreatedByID");
            entity.Property(e => e.UpdatedById).HasColumnName("UpdatedByID");

            entity.HasOne(e => e.Category)
                .WithMany(c => c.NewsArticles)
                .HasForeignKey(e => e.CategoryId)
                .HasConstraintName("FK_NewsArticle_Category")
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.CreatedBy)
                .WithMany(a => a.CreatedNewsArticles)
                .HasForeignKey(e => e.CreatedById)
                .HasConstraintName("FK_NewsArticle_SystemAccount")
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<NewsTag>(entity =>
        {
            entity.HasKey(e => new { e.NewsArticleId, e.TagId });

            entity.Property(e => e.NewsArticleId).HasColumnName("NewsArticleID").HasMaxLength(20);
            entity.Property(e => e.TagId).HasColumnName("TagID");

            entity.HasOne(e => e.NewsArticle)
                .WithMany(a => a.NewsTags)
                .HasForeignKey(e => e.NewsArticleId)
                .HasConstraintName("FK_NewsTag_NewsArticle");

            entity.HasOne(e => e.Tag)
                .WithMany(t => t.NewsTags)
                .HasForeignKey(e => e.TagId)
                .HasConstraintName("FK_NewsTag_Tag");
        });
    }
}

