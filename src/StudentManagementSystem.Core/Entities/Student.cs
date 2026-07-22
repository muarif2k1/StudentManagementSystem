using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Core.Entities;

public class Student
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    public int Age { get; set; }

    [Required]
    [MaxLength(100)]
    public string Course { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedDate { get; set; }

    /// <summary>
    /// Soft-delete flag. Records are never physically removed so that
    /// history/audit trails remain intact.
    /// </summary>
    public bool IsDeleted { get; set; } = false;
}
