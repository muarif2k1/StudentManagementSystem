namespace StudentManagementSystem.Core.Entities;

/// <summary>
/// Minimal application user used to authenticate against the JWT-secured API.
/// </summary>
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "Admin";
}
