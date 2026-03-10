using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestingSystem.Models;

namespace TestingSystem.Data.Configurations
{
    class QuestionOptionConfiguration : IEntityTypeConfiguration<QuestionOption>
    {
        public void Configure(EntityTypeBuilder<QuestionOption> builder)
        {
            builder.ToTable("QuestionOptions");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("id");

            builder.Property(x => x.QuestionId)
                .HasColumnName("question_id")
                .IsRequired();

            builder.HasOne(x => x.Question)
                .WithMany(q => q.Options)
                .HasForeignKey(x => x.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.Text)
                .HasColumnName("text")
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(x => x.IsCorrect)
                .HasColumnName("is_correct")
                .HasDefaultValue(false);
        }
    }
}