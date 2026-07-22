using System.Net;
using System.Text.Json;
using FluentValidation;
using StudentManagementSystem.Core.DTOs;
using StudentManagementSystem.Core.Exceptions;
using ValidationException = StudentManagementSystem.Core.Exceptions.ValidationException;

namespace StudentManagementSystem.API.Middleware;

/// <summary>
/// Central place where every unhandled exception in the pipeline is caught,
/// logged, and translated into a consistent JSON error response so that no
/// stack trace or internal detail ever leaks to the client.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message, errors) = MapException(exception);

        if (statusCode == HttpStatusCode.InternalServerError)
        {
            _logger.LogError(exception, "Unhandled exception occurred processing {Method} {Path}",
                context.Request.Method, context.Request.Path);
        }
        else
        {
            _logger.LogWarning("Handled exception ({StatusCode}) on {Method} {Path}: {Message}",
                (int)statusCode, context.Request.Method, context.Request.Path, exception.Message);
        }

        var response = ApiResponse<object>.FailureResponse(message, errors);

        // Only expose exception details in Development to avoid leaking internals in production.
        if (_environment.IsDevelopment() && statusCode == HttpStatusCode.InternalServerError)
        {
            response.Errors = new List<string> { exception.ToString() };
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }

    private static (HttpStatusCode StatusCode, string Message, List<string>? Errors) MapException(Exception exception)
        => exception switch
        {
            NotFoundException notFound => (HttpStatusCode.NotFound, notFound.Message, null),
            ValidationException validation => (HttpStatusCode.BadRequest, validation.Message, validation.Errors),
            FluentValidation.ValidationException fluentValidation => (
                HttpStatusCode.BadRequest,
                "One or more validation errors occurred.",
                fluentValidation.Errors.Select(e => e.ErrorMessage).ToList()),
            ConflictException conflict => (HttpStatusCode.Conflict, conflict.Message, null),
            UnauthorizedAppException unauthorized => (HttpStatusCode.Unauthorized, unauthorized.Message, null),
            UnauthorizedAccessException => (HttpStatusCode.Forbidden, "You do not have permission to perform this action.", null),
            ArgumentException argument => (HttpStatusCode.BadRequest, argument.Message, null),
            _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred. Please try again later.", null)
        };
}
