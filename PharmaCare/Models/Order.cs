namespace PharmaCare.Models;

/// <summary>
/// Represents a customer order with status tracking and optional PDF bill path.
/// </summary>
public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int? CashierId { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal Discount { get; set; }
    public decimal FinalAmount { get; set; }
    public string Status { get; set; } = "Pending"; // Pending | Completed | Cancelled
    public string? BillPdfPath { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public User Customer { get; set; } = null!;
    public User? Cashier { get; set; }
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
