using StudentManagementSystem.Core.Common;
using StudentManagementSystem.Core.DTOs;

namespace StudentManagementSystem.Core.Interfaces;

public interface IStudentService
{
    Task<PagedResult<StudentDto>> GetAllAsync(StudentQueryParameters parameters);
    Task<StudentDto> GetByIdAsync(int id);
    Task<StudentDto> CreateAsync(CreateStudentDto dto);
    Task<StudentDto> UpdateAsync(int id, UpdateStudentDto dto);
    Task DeleteAsync(int id);
}
