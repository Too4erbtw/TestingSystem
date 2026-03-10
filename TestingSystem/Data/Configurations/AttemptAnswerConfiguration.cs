using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestingSystem.Models;

namespace TestingSystem.Data.Configurations
{
    class AttemptAnswerConfiguration : IEntityTypeConfiguration<AttemptAnswer>
    {
        public void Configure(EntityTypeBuilder<AttemptAnswer> builder)
        {
            builder.ToTable("AttemptAnswers");

            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id).HasColumnName("id");

            builder.Property(a => a.AttemptId)
                .HasColumnName("attempt_id")
                .IsRequired();

            builder.HasOne(a => a.Attempt)
                .WithMany(t => t.Answers)
                .HasForeignKey(a => a.AttemptId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(a => a.QuestionId)
                .HasColumnName("question_id")
                .IsRequired();

            builder.HasOne(a => a.Question)
                .WithMany(q => q.AttemptAnswers)
                .HasForeignKey(a => a.QuestionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(a => a.SelectedOptionId)
                .HasColumnName("selected_option_id");

            builder.HasOne(a => a.SelectedOption)
                .WithMany(o => o.Answers)
                .HasForeignKey(a => a.SelectedOptionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(a => a.TextAnswer)
                .HasColumnName("text_answer")
                .HasMaxLength(2000);
        }
    }
}