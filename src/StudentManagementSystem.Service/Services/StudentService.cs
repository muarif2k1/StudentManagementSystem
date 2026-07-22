using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.Logging;
using StudentManagementSystem.Core.Common;
using StudentManagementSystem.Core.DTOs;
using StudentManagementSystem.Core.Entities;
using StudentManagementSystem.Core.Exceptions;
using StudentManagementSystem.Core.Interfaces;
using ValidationException = StudentManagementSystem.Core.Exceptions.ValidationException;

namespace StudentManagementSystem.Service.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repository;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateStudentDto> _createValidator;
    private readonly IValidator<UpdateStudentDto> _updateValidator;
    private readonly ILogger<StudentService> _logger;

    public StudentService(
        IStudentRepository repository,
        IMapper mapper,
        IValidator<CreateStudentDto> createValidator,
        IValidator<UpdateStudentDto> updateValidator,
        ILogger<StudentService> logger)
    {
        _repository = repository;
        _mapper = mapper;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    public async Task<PagedResult<StudentDto>> GetAllAsync(StudentQueryParameters parameters)
    {
        var (items, totalCount) = await _repository.GetAllAsync(parameters);

        return new PagedResult<StudentDto>
        {
            Items = _mapper.Map<IEnumerable<StudentDto>>(items),
            PageNumber = parameters.PageNumber,
            PageSize = parameters.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<StudentDto> GetByIdAsync(int id)
    {
        var student = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Student), id);

        return _mapper.Map<StudentDto>(student);
    }

    public async Task<StudentDto> CreateAsync(CreateStudentDto dto)
    {
        var validationResult = await _createValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors.Select(e => e.ErrorMessage));
        }

        var existing = await _repository.GetByEmailAsync(dto.Email);
        if (existing != null)
        {
            throw new ConflictException($"A student with email '{dto.Email}' already exists.");
        }

        var student = _mapper.Map<Student>(dto);
        student.CreatedDate = DateTime.UtcNow;

        await _repository.AddAsync(student);
        await _repository.SaveChangesAsync();

        _logger.LogInformation("Created student {StudentId} ({Email})", student.Id, student.Email);

        return _mapper.Map<StudentDto>(student);
    }

    public async Task<StudentDto> UpdateAsync(int id, UpdateStudentDto dto)
    {
        var validationResult = await _updateValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors.Select(e => e.ErrorMessage));
        }

        var student = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Student), id);

        var existing = await _repository.GetByEmailAsync(dto.Email);
        if (existing != null && existing.Id != id)
        {
            throw new ConflictException($"A student with email '{dto.Email}' already exists.");
        }

        student.Name = dto.Name;
        student.Email = dto.Email;
        student.Age = dto.Age;
        student.Course = dto.Course;

        _repository.Update(student);
        await _repository.SaveChangesAsync();

        _logger.LogInformation("Updated student {StudentId}", student.Id);

        return _mapper.Map<StudentDto>(student);
    }

    public async Task DeleteAsync(int id)
    {
        var student = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Student), id);

        _repository.Delete(student);
        await _repository.SaveChangesAsync();

        _logger.LogInformation("Deleted student {StudentId}", id);
    }
}
