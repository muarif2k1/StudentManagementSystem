using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentManagementSystem.Core.Entities;

namespace StudentManagementSystem.Infrastructure.Data.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Students");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(s => s.Course)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.CreatedDate)
            .IsRequired();

        builder.HasIndex(s => s.Email).IsUnique();

        // Global query filter: soft-deleted students never appear in normal queries.
        builder.HasQueryFilter(s => !s.IsDeleted);
    }
}
