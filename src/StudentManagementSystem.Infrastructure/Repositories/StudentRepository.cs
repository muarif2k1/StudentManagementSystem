using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Core.Common;
using StudentManagementSystem.Core.Entities;
using StudentManagementSystem.Core.Interfaces;
using StudentManagementSystem.Infrastructure.Data;

namespace StudentManagementSystem.Infrastructure.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _context;

    public StudentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(IEnumerable<Student> Items, int TotalCount)> GetAllAsync(StudentQueryParameters parameters)
    {
        IQueryable<Student> query = _context.Students.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
        {
            var term = parameters.SearchTerm.Trim().ToLower();
            query = query.Where(s =>
                s.Name.ToLower().Contains(term) ||
                s.Email.ToLower().Contains(term) ||
                s.Course.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(parameters.Course))
        {
            query = query.Where(s => s.Course.ToLower() == parameters.Course.Trim().ToLower());
        }

        query = ApplySorting(query, parameters.SortBy, parameters.SortDescending);

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((parameters.PageNumber - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    private static IQueryable<Student> ApplySorting(IQueryable<Student> query, string? sortBy, bool descending)
    {
        return (sortBy?.ToLower()) switch
        {
            "name" => descending ? query.OrderByDescending(s => s.Name) : query.OrderBy(s => s.Name),
            "email" => descending ? query.OrderByDescending(s => s.Email) : query.OrderBy(s => s.Email),
            "age" => descending ? query.OrderByDescending(s => s.Age) : query.OrderBy(s => s.Age),
            "course" => descending ? query.OrderByDescending(s => s.Course) : query.OrderBy(s => s.Course),
            _ => descending ? query.OrderByDescending(s => s.CreatedDate) : query.OrderBy(s => s.CreatedDate)
        };
    }

    public async Task<Student?> GetByIdAsync(int id)
        => await _context.Students.FirstOrDefaultAsync(s => s.Id == id);

    public async Task<Student?> GetByEmailAsync(string email)
        => await _context.Students.FirstOrDefaultAsync(s => s.Email.ToLower() == email.ToLower());

    public async Task<Student> AddAsync(Student student)
    {
        await _context.Students.AddAsync(student);
        return student;
    }

    public void Update(Student student)
    {
        student.UpdatedDate = DateTime.UtcNow;
        _context.Students.Update(student);
    }

    public void Delete(Student student)
    {
        // Soft delete keeps historical data intact instead of a hard DELETE.
        student.IsDeleted = true;
        student.UpdatedDate = DateTime.UtcNow;
        _context.Students.Update(student);
    }

    public async Task<bool> ExistsAsync(int id)
        => await _context.Students.AnyAsync(s => s.Id == id);

    public async Task<int> SaveChangesAsync()
        => await _context.SaveChangesAsync();
}
