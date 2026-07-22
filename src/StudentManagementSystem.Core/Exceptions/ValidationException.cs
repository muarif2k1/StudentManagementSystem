namespace StudentManagementSystem.Core.Exceptions;

public class ValidationException : AppException
{
    public List<string> Errors { get; }

    public ValidationException(IEnumerable<string> errors) : base("One or more validation errors occurred.")
    {
        Errors = errors.ToList();
    }

    public ValidationException(string error) : base(error)
    {
        Errors = new List<string> { error };
    }
}
