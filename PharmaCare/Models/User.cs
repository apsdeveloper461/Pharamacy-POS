namespace PharmaCare.Models;

/// <summary>
/// Represents a system user (Admin, Cashier, or Manager).
/// Supports soft delete via IsActive flag.
/// 
/// Roles:
/// - Admin: Full system access, user management, CSV import, product management
/// - Cashier: POS operations, can place orders and generate bills
/// - Manager: Inventory management, order oversight, sales reports
/// </summary>
public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "Cashier"; // Admin | Cashier | Manager
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
