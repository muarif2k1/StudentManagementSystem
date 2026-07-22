using AutoMapper;
using FluentAssertions;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Moq;
using StudentManagementSystem.Core.Common;
using StudentManagementSystem.Core.DTOs;
using StudentManagementSystem.Core.Entities;
using StudentManagementSystem.Core.Exceptions;
using StudentManagementSystem.Core.Interfaces;
using StudentManagementSystem.Service.Mapping;
using StudentManagementSystem.Service.Services;
using StudentManagementSystem.Service.Validators;
using Xunit;
using ValidationException = StudentManagementSystem.Core.Exceptions.ValidationException;

namespace StudentManagementSystem.Tests.Services;

public class StudentServiceTests
{
    private readonly Mock<IStudentRepository> _repositoryMock;
    private readonly IMapper _mapper;
    private readonly StudentService _sut;

    public StudentServiceTests()
    {
        _repositoryMock = new Mock<IStudentRepository>();

        var mapperConfig = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = mapperConfig.CreateMapper();

        var createValidator = new CreateStudentDtoValidator();
        var updateValidator = new UpdateStudentDtoValidator();
        var logger = new Mock<ILogger<StudentService>>();

        _sut = new StudentService(_repositoryMock.Object, _mapper, createValidator, updateValidator, logger.Object);
    }

    [Fact]
    public async Task GetByIdAsync_WhenStudentExists_ReturnsMappedDto()
    {
        var student = new Student { Id = 1, Name = "Jane Doe", Email = "jane@example.com", Age = 21, Course = "CS" };
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(student);

        var result = await _sut.GetByIdAsync(1);

        result.Should().NotBeNull();
        result.Name.Should().Be("Jane Doe");
        result.Email.Should().Be("jane@example.com");
    }

    [Fact]
    public async Task GetByIdAsync_WhenStudentDoesNotExist_ThrowsNotFoundException()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Student?)null);

        var act = async () => await _sut.GetByIdAsync(99);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task CreateAsync_WithValidData_CreatesStudent()
    {
        var dto = new CreateStudentDto { Name = "John Smith", Email = "john@example.com", Age = 22, Course = "Math" };

        _repositoryMock.Setup(r => r.GetByEmailAsync(dto.Email)).ReturnsAsync((Student?)null);
        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Student>()))
            .ReturnsAsync((Student s) => { s.Id = 1; return s; });
        _repositoryMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

        var result = await _sut.CreateAsync(dto);

        result.Id.Should().Be(1);
        result.Name.Should().Be("John Smith");
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Student>()), Times.Once);
        _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithInvalidEmail_ThrowsValidationException()
    {
        var dto = new CreateStudentDto { Name = "John Smith", Email = "not-an-email", Age = 22, Course = "Math" };

        var act = async () => await _sut.CreateAsync(dto);

        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateEmail_ThrowsConflictException()
    {
        var dto = new CreateStudentDto { Name = "John Smith", Email = "existing@example.com", Age = 22, Course = "Math" };
        _repositoryMock.Setup(r => r.GetByEmailAsync(dto.Email))
            .ReturnsAsync(new Student { Id = 5, Email = dto.Email });

        var act = async () => await _sut.CreateAsync(dto);

        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task UpdateAsync_WhenStudentDoesNotExist_ThrowsNotFoundException()
    {
        var dto = new UpdateStudentDto { Name = "Jane", Email = "jane@example.com", Age = 20, Course = "CS" };
        _repositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Student?)null);

        var act = async () => await _sut.UpdateAsync(1, dto);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task DeleteAsync_WhenStudentExists_CallsRepositoryDelete()
    {
        var student = new Student { Id = 1, Name = "Jane", Email = "jane@example.com", Age = 20, Course = "CS" };
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(student);
        _repositoryMock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

        await _sut.DeleteAsync(1);

        _repositoryMock.Verify(r => r.Delete(student), Times.Once);
        _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsPagedResult()
    {
        var students = new List<Student>
        {
            new() { Id = 1, Name = "A", Email = "a@example.com", Age = 20, Course = "CS" },
            new() { Id = 2, Name = "B", Email = "b@example.com", Age = 21, Course = "Math" }
        };
        _repositoryMock.Setup(r => r.GetAllAsync(It.IsAny<StudentQueryParameters>()))
            .ReturnsAsync((students, students.Count));

        var result = await _sut.GetAllAsync(new StudentQueryParameters { PageNumber = 1, PageSize = 10 });

        result.TotalCount.Should().Be(2);
        result.Items.Should().HaveCount(2);
    }
}
