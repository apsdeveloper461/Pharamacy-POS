namespace PharmaCare.Models;

/// <summary>
/// Represents a system user (Admin, Cashier, or Customer).
/// Supports soft delete via IsActive flag.
/// </summary>
public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "Customer"; // Admin | Cashier | Customer
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
