using System.Windows;

namespace PharmaCare.Helpers;

/// <summary>
/// Centralized notification service for all user messages (DRY principle).
/// Shows MessageBox alerts with consistent styling.
/// </summary>
public static class NotificationService
{
    /// <summary>
    /// Shows an informational message.
    /// </summary>
    public static void ShowInfo(string title, string message)
    {
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
    }

    /// <summary>
    /// Shows a warning message.
    /// </summary>
    public static void ShowWarning(string title, string message)
    {
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    /// <summary>
    /// Shows an error message.
    /// </summary>
    public static void ShowError(string title, string message)
    {
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
    }

    /// <summary>
    /// Shows a confirmation dialog and returns user's choice.
    /// </summary>
    public static bool ShowConfirm(string title, string message)
    {
        var result = MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question);
        return result == MessageBoxResult.Yes;
    }

    /// <summary>
    /// Shows a success message.
    /// </summary>
    public static void ShowSuccess(string title, string message)
    {
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
