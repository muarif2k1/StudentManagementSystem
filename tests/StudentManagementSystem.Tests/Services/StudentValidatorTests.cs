using FluentAssertions;
using StudentManagementSystem.Core.DTOs;
using StudentManagementSystem.Service.Validators;
using Xunit;

namespace StudentManagementSystem.Tests.Services;

public class StudentValidatorTests
{
    private readonly CreateStudentDtoValidator _validator = new();

    [Fact]
    public void Validate_WithValidDto_HasNoErrors()
    {
        var dto = new CreateStudentDto { Name = "Alice", Email = "alice@example.com", Age = 20, Course = "CS" };

        var result = _validator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("", "alice@example.com", 20, "CS")]      // missing name
    [InlineData("Alice", "not-an-email", 20, "CS")]       // invalid email
    [InlineData("Alice", "alice@example.com", 0, "CS")]   // age out of range
    [InlineData("Alice", "alice@example.com", 20, "")]    // missing course
    public void Validate_WithInvalidData_HasErrors(string name, string email, int age, string course)
    {
        var dto = new CreateStudentDto { Name = name, Email = email, Age = age, Course = course };

        var result = _validator.Validate(dto);

        result.IsValid.Should().BeFalse();
    }
}
