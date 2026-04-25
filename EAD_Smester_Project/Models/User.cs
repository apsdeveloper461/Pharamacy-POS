namespace EAD_Smester_Project.Models;

public sealed class User
{
    public int Id { get; init; }
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public UserRole Role { get; init; }
    public bool IsActive { get; init; } = true;
}
