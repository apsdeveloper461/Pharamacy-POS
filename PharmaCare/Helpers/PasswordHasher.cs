using BCrypt.Net;

namespace PharmaCare.Helpers;

/// <summary>
/// Handles password hashing and verification using BCrypt.Net.
/// </summary>
public static class PasswordHasher
{
    /// <summary>
    /// Hashes a plain-text password using BCrypt with 12 salt rounds.
    /// </summary>
    public static string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
    }

    /// <summary>
    /// Verifies a plain-text password against a stored BCrypt hash.
    /// </summary>
    public static bool VerifyPassword(string password, string hash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
        catch
        {
            return false;
        }
    }
}
