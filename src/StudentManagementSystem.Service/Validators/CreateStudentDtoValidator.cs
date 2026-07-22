using FluentValidation;
using StudentManagementSystem.Core.DTOs;

namespace StudentManagementSystem.Service.Validators;

public class CreateStudentDtoValidator : AbstractValidator<CreateStudentDto>
{
    public CreateStudentDtoValidator()
    {
        RuleFor(s => s.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");

        RuleFor(s => s.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email must be a valid email address.")
            .MaximumLength(150).WithMessage("Email must not exceed 150 characters.");

        RuleFor(s => s.Age)
            .InclusiveBetween(1, 120).WithMessage("Age must be between 1 and 120.");

        RuleFor(s => s.Course)
            .NotEmpty().WithMessage("Course is required.")
            .MaximumLength(100).WithMessage("Course must not exceed 100 characters.");
    }
}
