using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Core.Common;
using StudentManagementSystem.Core.Entities;
using StudentManagementSystem.Infrastructure.Data;
using StudentManagementSystem.Infrastructure.Repositories;
using Xunit;

namespace StudentManagementSystem.Tests.Services;

public class StudentRepositoryTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task AddAsync_Then_SaveChanges_PersistsStudent()
    {
        await using var context = CreateContext();
        var repository = new StudentRepository(context);

        var student = new Student { Name = "Alice", Email = "alice@example.com", Age = 20, Course = "Physics" };
        await repository.AddAsync(student);
        await repository.SaveChangesAsync();

        var saved = await repository.GetByEmailAsync("alice@example.com");
        saved.Should().NotBeNull();
        saved!.Name.Should().Be("Alice");
    }

    [Fact]
    public async Task Delete_SoftDeletesStudent_SoItNoLongerAppearsInQueries()
    {
        await using var context = CreateContext();
        var repository = new StudentRepository(context);

        var student = new Student { Name = "Bob", Email = "bob@example.com", Age = 22, Course = "Chemistry" };
        await repository.AddAsync(student);
        await repository.SaveChangesAsync();

        repository.Delete(student);
        await repository.SaveChangesAsync();

        var found = await repository.GetByIdAsync(student.Id);
        found.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_FiltersBySearchTermAndPaginates()
    {
        await using var context = CreateContext();
        var repository = new StudentRepository(context);

        for (var i = 1; i <= 5; i++)
        {
            await repository.AddAsync(new Student
            {
                Name = $"Student {i}",
                Email = $"student{i}@example.com",
                Age = 18 + i,
                Course = i % 2 == 0 ? "Math" : "CS"
            });
        }
        await repository.SaveChangesAsync();

        var (items, total) = await repository.GetAllAsync(new StudentQueryParameters
        {
            PageNumber = 1,
            PageSize = 2,
            Course = "Math"
        });

        total.Should().Be(2);
        items.Should().HaveCount(2);
        items.Should().OnlyContain(s => s.Course == "Math");
    }
}
