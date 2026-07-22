using StudentManagementSystem.Core.Entities;

namespace StudentManagementSystem.Core.Interfaces;

public interface ITokenService
{
    string GenerateToken(User user, out DateTime expiresAt);
}
