namespace StudentManagementSystem.Core.Exceptions;

/// <summary>
/// Base type for all deliberate, "expected" application exceptions.
/// The global exception middleware maps these to appropriate HTTP status codes.
/// </summary>
public abstract class AppException : Exception
{
    protected AppException(string message) : base(message) { }
}
