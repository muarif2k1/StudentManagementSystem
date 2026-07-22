using StudentManagementSystem.Core.DTOs;

namespace StudentManagementSystem.Core.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto request);
}
