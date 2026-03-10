using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestingSystem.Models;

namespace TestingSystem.Data.Configurations
{
    class QuestionConfiguration : IEntityTypeConfiguration<Question>
    {
        public void Configure(EntityTypeBuilder<Question> builder)
        {
            builder.ToTable("Questions");

            builder.HasKey(q => q.Id);
            builder.Property(q => q.Id).HasColumnName("id");

            builder.Property(q => q.TestId)
                .HasColumnName("test_id")
                .IsRequired();

            builder.HasOne(q => q.Test)
                .WithMany(t => t.Questions)
                .HasForeignKey(q => q.TestId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(q => q.Type)
                .HasColumnName("type")
                .IsRequired();

            builder.Property(q => q.Text)
                .HasColumnName("text")
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(q => q.Order)
                .HasColumnName("order")
                .IsRequired();
        }
    }
}