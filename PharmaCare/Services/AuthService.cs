using Microsoft.EntityFrameworkCore;
using PharmaCare.Data;
using PharmaCare.Helpers;
using PharmaCare.Models;

namespace PharmaCare.ViewModels.Auth;

/// <summary>
/// Authentication service for user login.
/// Validates credentials against database using BCrypt for password verification.
/// </summary>
public class AuthService
{
    private readonly AppDbContext _context;

    public AuthService()
    {
        _context = new AppDbContext();
    }

    /// <summary>
    /// Authenticates a user by email and password.
    /// Returns the User object if authentication succeeds, null otherwise.
    /// </summary>
    public async Task<User?> AuthenticateAsync(string email, string password)
    {
        try
        {
            // Find user by email
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
                return null;

            // Verify password using BCrypt
            if (!PasswordHasher.VerifyPassword(password, user.PasswordHash))
                return null;

            return user;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"AuthService error: {ex}");
            return null;
        }
    }

    /// <summary>
    /// Registers a new user (for future admin user creation feature).
    /// </summary>
    public async Task<User?> RegisterAsync(string fullName, string email, string password, string role = "Cashier")
    {
        try
        {
            // Check if email already exists
            var existing = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (existing != null)
                return null;

            var user = new User
            {
                FullName = fullName,
                Email = email,
                PasswordHash = PasswordHasher.HashPassword(password),
                Role = role,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Register error: {ex}");
            return null;
        }
    }
}
