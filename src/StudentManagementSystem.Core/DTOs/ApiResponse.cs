namespace StudentManagementSystem.Core.DTOs;

/// <summary>
/// Uniform envelope for every API response so consumers can rely on a
/// single, predictable shape regardless of the endpoint.
/// </summary>
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string>? Errors { get; set; }

    public static ApiResponse<T> SuccessResponse(T data, string message = "Request successful")
        => new() { Success = true, Message = message, Data = data };

    public static ApiResponse<T> FailureResponse(string message, List<string>? errors = null)
        => new() { Success = false, Message = message, Data = default, Errors = errors };
}
