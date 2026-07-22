using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentManagementSystem.Core.Entities;

namespace StudentManagementSystem.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Username).IsRequired().HasMaxLength(50);
        builder.HasIndex(u => u.Username).IsUnique();
        builder.Property(u => u.PasswordHash).IsRequired();
        builder.Property(u => u.Role).IsRequired().HasMaxLength(30);

        // Seeded admin user. Password is "Admin@123" hashed with BCrypt.
        // Generated ahead of time so no code needs to run at startup to seed it.
        builder.HasData(new User
        {
            Id = 1,
            Username = "admin",
            PasswordHash = "$2b$11$pynO/Jm8DgB7yGFshFN8hOPs1lPfB23MPToDK9o7T.rs1ov/Ypsbi",
            Role = "Admin"
        });
    }
}
