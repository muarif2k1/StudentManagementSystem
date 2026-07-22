using StudentManagementSystem.Core.Common;
using StudentManagementSystem.Core.Entities;

namespace StudentManagementSystem.Core.Interfaces;

public interface IStudentRepository
{
    Task<(IEnumerable<Student> Items, int TotalCount)> GetAllAsync(StudentQueryParameters parameters);
    Task<Student?> GetByIdAsync(int id);
    Task<Student?> GetByEmailAsync(string email);
    Task<Student> AddAsync(Student student);
    void Update(Student student);
    void Delete(Student student);
    Task<bool> ExistsAsync(int id);
    Task<int> SaveChangesAsync();
}
