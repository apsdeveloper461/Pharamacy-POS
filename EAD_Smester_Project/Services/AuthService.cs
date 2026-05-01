using EAD_Smester_Project.Data;
using EAD_Smester_Project.Models;
using Microsoft.EntityFrameworkCore;

namespace EAD_Smester_Project.Services;

public sealed class AuthService(AppDbContextFactory dbContextFactory) : IAuthService
{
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

        using var dbContext = dbContextFactory.CreateDbContext();
        user = dbContext.Users
            .Include(u => u.Role)
            .FirstOrDefault(u => u.Username == username.Trim());

        if (user is null)
        {
            validationMessage = "Invalid username or password.";
            return false;
        }

        if (!user.Password.Equals(password, StringComparison.Ordinal))
        {
            validationMessage = "Invalid username or password.";
            user = null;
            return false;
        }

        if (!user.IsActive)
        {
            validationMessage = "This user is inactive. Contact admin.";
            user = null;
            return false;
        }

        if (user.Role is null || !user.Role.IsActive)
        {
            validationMessage = "This role is inactive. Contact admin.";
            user = null;
            return false;
        }

        validationMessage = string.Empty;
        return true;
    }
}
