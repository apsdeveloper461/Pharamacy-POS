using PharmaCare.Models;

namespace PharmaCare.Helpers;

/// <summary>
/// Centralized session management for the currently logged-in user.
/// Stores role, permissions, and user context globally across the app.
/// </summary>
public static class SessionManager
{
    private static User? _currentUser;

    /// <summary>
    /// Gets or sets the currently logged-in user.
    /// </summary>
    public static User? CurrentUser
    {
        get => _currentUser;
        set => _currentUser = value;
    }

    /// <summary>
    /// Gets the current user's ID (throws if not logged in).
    /// </summary>
    public static int CurrentUserId => _currentUser?.Id ?? throw new InvalidOperationException("No user logged in");

    /// <summary>
    /// Gets the current user's role (Admin, Cashier, Customer).
    /// </summary>
    public static string CurrentRole => _currentUser?.Role ?? "Guest";

    /// <summary>
    /// Checks if user is logged in.
    /// </summary>
    public static bool IsLoggedIn => _currentUser != null;

    /// <summary>
    /// Checks if current user has Admin role.
    /// </summary>
    public static bool IsAdmin => CurrentRole == "Admin";

    /// <summary>
    /// Checks if current user has Cashier role.
    /// </summary>
    public static bool IsCashier => CurrentRole == "Cashier";

    /// <summary>
    /// Checks if current user has Customer role.
    /// </summary>
    public static bool IsCustomer => CurrentRole == "Customer";

    /// <summary>
    /// Clears the current session (logout).
    /// </summary>
    public static void Clear()
    {
        _currentUser = null;
    }
}
