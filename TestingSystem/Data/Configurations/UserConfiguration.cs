using System;
using System.Collections.Generic;
using System.Text;
using TestingSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TestingSystem.Data.Configurations
{
    class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.Id);
            builder.Property(u => u.Id).HasColumnName("id");

            builder.Property(u => u.Username).HasColumnName("username")
                .IsRequired()
                .HasMaxLength(30);
            builder.HasIndex(u => u.Username).IsUnique();
            builder.Property(u => u.Email).HasColumnName("email")
                .IsRequired()
                .HasMaxLength(100);
            builder.HasIndex(u => u.Email).IsUnique();
            builder.Property(u => u.Password).HasColumnName("password")
                .IsRequired()
                .HasMaxLength(255);
            builder.Property(u => u.IsDeleted).HasColumnName("is_deleted")
                .HasDefaultValue(false);
            builder.Property(u => u.CreatedAt).HasColumnName("created_at")
                .HasDefaultValueSql("GETDATE()");
            builder.HasQueryFilter(u => !u.IsDeleted);
        }
    }
}
