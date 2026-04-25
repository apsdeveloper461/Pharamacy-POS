using EAD_Smester_Project.Models;

namespace EAD_Smester_Project.Services;

public sealed class AuthService : IAuthService
{
    private readonly IReadOnlyList<User> _users =
    [
        new() { Id = 1, Username = "admin", Password = "admin123", Role = UserRole.Admin, IsActive = true },
        new() { Id = 2, Username = "cashier", Password = "cashier123", Role = UserRole.Cashier, IsActive = true },
        new() { Id = 3, Username = "manager", Password = "manager123", Role = UserRole.Manager, IsActive = true }
    ];

    public bool TryLogin(string username, string password, out User? user, out string validationMessage)
    {
        user = null;

        if (string.IsNullOrWhiteSpace(username))
        {
            validationMessage = "Username is required.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            validationMessage = "Password is required.";
            return false;
        }

        user = _users.FirstOrDefault(u => u.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase));
        if (user is null)
        {
            validationMessage = "Invalid username or password.";
            return false;
        }

        if (!user.IsActive)
        {
            validationMessage = "This user is inactive. Contact admin.";
            user = null;
            return false;
        }

        if (!user.Password.Equals(password))
        {
            validationMessage = "Invalid username or password.";
            user = null;
            return false;
        }

        validationMessage = string.Empty;
        return true;
    }
}
