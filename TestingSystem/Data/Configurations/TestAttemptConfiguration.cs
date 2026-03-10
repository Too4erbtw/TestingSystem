using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestingSystem.Models;

namespace TestingSystem.Data.Configurations
{
    class TestAttemptConfiguration : IEntityTypeConfiguration<TestAttempt>
    {
        public void Configure(EntityTypeBuilder<TestAttempt> builder)
        {
            builder.ToTable("TestAttempts");

            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id).HasColumnName("id");

            builder.Property(a => a.UserId)
                .HasColumnName("user_id");

            builder.HasOne(a => a.User)
                .WithMany(u => u.Attempts)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Property(a => a.TestId)
                .HasColumnName("test_id")
                .IsRequired();

            builder.HasOne(a => a.Test)
                .WithMany(t => t.Attempts)
                .HasForeignKey(a => a.TestId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(a => a.Score)
                .HasColumnName("score")
                .HasDefaultValue(0);

            builder.Property(a => a.StartedAt)
                .HasColumnName("started_at")
                .HasDefaultValueSql("GETDATE()");

            builder.Property(a => a.FinishedAt)
                .HasColumnName("finished_at");
        }
    }
}