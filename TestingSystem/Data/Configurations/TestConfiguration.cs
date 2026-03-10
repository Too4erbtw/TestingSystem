using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestingSystem.Models;

namespace TestingSystem.Data.Configurations
{
    class TestConfiguration : IEntityTypeConfiguration<Test>
    {
        public void Configure(EntityTypeBuilder<Test> builder)
        {
            builder.ToTable("Tests");

            builder.HasKey(t => t.Id);
            builder.Property(t => t.Id).HasColumnName("id");

            builder.Property(t => t.Title)
                .HasColumnName("title")
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(t => t.Description)
                .HasColumnName("description")
                .HasMaxLength(1000);

            builder.Property(t => t.AccessType)
                .HasColumnName("access_type")
                .IsRequired();

            builder.Property(t => t.AccessCode)
                .HasColumnName("access_code")
                .HasMaxLength(50);

            builder.Property(t => t.IsPublished)
                .HasColumnName("is_published")
                .HasDefaultValue(false);

            builder.Property(t => t.IsDeleted)
                .HasColumnName("is_deleted")
                .HasDefaultValue(false);

            builder.Property(t => t.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("GETDATE()");

            builder.Property(t => t.AuthorId)
                .HasColumnName("author_id")
                .IsRequired();

            builder.HasOne(t => t.Author)
                .WithMany(u => u.CreatedTests)
                .HasForeignKey(t => t.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(t => !t.IsDeleted);
        }
    }
}