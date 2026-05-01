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
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException("Username and password are required.");
        }

        using var dbContext = dbContextFactory.CreateDbContext();

        var existingUser = dbContext.Users.FirstOrDefault(u => u.Username == username);
        if (existingUser is not null)
        {
            throw new InvalidOperationException("Username already exists.");
        }

        var user = new User
        {
            Username = username.Trim(),
            Password = password,
            RoleId = roleId,
            IsActive = true
        };

        dbContext.Users.Add(user);
        dbContext.SaveChanges();

        dbContext.Entry(user).Reference(u => u.Role).Load();
        return user;
    }

    public User UpdateUser(int userId, string username, int roleId, bool isActive, string? password = null)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            throw new InvalidOperationException("Username is required.");
        }

        using var dbContext = dbContextFactory.CreateDbContext();

        var user = dbContext.Users.FirstOrDefault(u => u.Id == userId)
            ?? throw new InvalidOperationException("User not found.");

        var existingWithUsername = dbContext.Users.FirstOrDefault(u => u.Username == username && u.Id != userId);
        if (existingWithUsername is not null)
        {
            throw new InvalidOperationException("Username already exists.");
        }

        user.Username = username.Trim();
        user.RoleId = roleId;
        user.IsActive = isActive;
        if (!string.IsNullOrWhiteSpace(password))
        {
            user.Password = password.Trim();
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
}
