using EAD_Smester_Project.Data;
using EAD_Smester_Project.Models;
using Microsoft.EntityFrameworkCore;

namespace EAD_Smester_Project.Services;

public sealed class UserService(AppDbContextFactory dbContextFactory) : IUserService
{
    public IReadOnlyList<User> GetAllUsers()
    {
        using var dbContext = dbContextFactory.CreateDbContext();

        return dbContext.Users
            .Include(u => u.Role)
            .OrderBy(u => u.Username)
            .ToList();
    }

    public User AddUser(string username, string password, int roleId)
    {
        using var dbContext = dbContextFactory.CreateDbContext();

        var validated = ValidateUser(dbContext, username, password, roleId, null, true);

        var user = new User
        {
            Username = validated.Username,
            Password = validated.Password,
            RoleId = validated.RoleId,
            IsActive = true
        };

        dbContext.Users.Add(user);
        dbContext.SaveChanges();

        dbContext.Entry(user).Reference(u => u.Role).Load();
        return user;
    }

    public User UpdateUser(int userId, string username, int roleId, bool isActive, string? password = null)
    {
        using var dbContext = dbContextFactory.CreateDbContext();

        var user = dbContext.Users.FirstOrDefault(u => u.Id == userId)
            ?? throw new InvalidOperationException("User not found.");

        var validated = ValidateUser(dbContext, username, password ?? string.Empty, roleId, userId, false);

        user.Username = validated.Username;
        user.RoleId = validated.RoleId;
        user.IsActive = isActive;
        if (!string.IsNullOrWhiteSpace(password))
        {
            user.Password = validated.Password;
        }

        dbContext.SaveChanges();
        dbContext.Entry(user).Reference(u => u.Role).Load();

        return user;
    }

    public void DeleteUser(int userId)
    {
        using var dbContext = dbContextFactory.CreateDbContext();

        var user = dbContext.Users.FirstOrDefault(u => u.Id == userId)
            ?? throw new InvalidOperationException("User not found.");

        dbContext.Users.Remove(user);
        dbContext.SaveChanges();
    }

    public IReadOnlyList<Role> GetAllRoles()
    {
        using var dbContext = dbContextFactory.CreateDbContext();

        return dbContext.Roles.OrderBy(r => r.Name).ToList();
    }

    public bool UsernameExists(string username, int? excludeUserId = null)
    {
        using var dbContext = dbContextFactory.CreateDbContext();

        var normalizedUsername = username.Trim();
        return dbContext.Users.Any(u => u.Username == normalizedUsername && u.Id != excludeUserId);
    }

    private static (string Username, string Password, int RoleId) ValidateUser(AppDbContext dbContext, string username, string password, int roleId, int? userId, bool isNewUser)
    {
        var normalizedUsername = username.Trim();
        var normalizedPassword = password.Trim();

        if (string.IsNullOrWhiteSpace(normalizedUsername))
        {
            throw new InvalidOperationException("Username is required.");
        }

        if (normalizedUsername.Length < 3)
        {
            throw new InvalidOperationException("Username must be at least 3 characters long.");
        }

        if (dbContext.Roles.All(r => r.Id != roleId))
        {
            throw new InvalidOperationException("Please select a valid role.");
        }

        if (isNewUser)
        {
            if (string.IsNullOrWhiteSpace(normalizedPassword))
            {
                throw new InvalidOperationException("Password is required for new users.");
            }
        }
        else if (!string.IsNullOrWhiteSpace(normalizedPassword) && normalizedPassword.Length < 6)
        {
            throw new InvalidOperationException("Password must be at least 6 characters long.");
        }

        if (isNewUser || !string.IsNullOrWhiteSpace(normalizedPassword))
        {
            if (normalizedPassword.Length < 6)
            {
                throw new InvalidOperationException("Password must be at least 6 characters long.");
            }
        }

        var duplicateUsername = dbContext.Users.Any(u => u.Username == normalizedUsername && u.Id != userId);
        if (duplicateUsername)
        {
            throw new InvalidOperationException("Username already exists.");
        }

        return (normalizedUsername, normalizedPassword, roleId);
    }
}
