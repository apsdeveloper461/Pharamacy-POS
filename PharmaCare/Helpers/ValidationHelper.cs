using System.Text.RegularExpressions;

namespace PharmaCare.Helpers;

/// <summary>
/// Centralized validation logic for all forms (DRY principle).
/// </summary>
public static class ValidationHelper
{
    /// <summary>
    /// Validates if a string is empty or whitespace.
    /// </summary>
    public static bool IsEmpty(string value)
    {
        return string.IsNullOrWhiteSpace(value);
    }

    /// <summary>
    /// Validates email format using regex.
    /// </summary>
    public static bool IsValidEmail(string email)
    {
        if (IsEmpty(email))
            return false;

        try
        {
            var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Validates password length (minimum 6 characters).
    /// </summary>
    public static bool IsValidPassword(string password)
    {
        return !IsEmpty(password) && password.Length >= 6;
    }

    /// <summary>
    /// Validates decimal price (must be > 0).
    /// </summary>
    public static bool IsValidPrice(decimal price)
    {
        return price > 0;
    }

    /// <summary>
    /// Validates integer stock (must be >= 0).
    /// </summary>
    public static bool IsValidStock(int stock)
    {
        return stock >= 0;
    }

    /// <summary>
    /// Validates expiry date (must be in the future).
    /// </summary>
    public static bool IsValidExpiryDate(DateTime expiryDate)
    {
        return expiryDate > DateTime.Now;
    }

    /// <summary>
    /// Validates if a discount percentage is in range [0, 100].
    /// </summary>
    public static bool IsValidDiscount(decimal discount)
    {
        return discount >= 0 && discount <= 100;
    }

    /// <summary>
    /// Validates barcode format (not empty).
    /// </summary>
    public static bool IsValidBarcode(string barcode)
    {
        return !IsEmpty(barcode) && barcode.Length > 0 && barcode.Length <= 50;
    }
}
