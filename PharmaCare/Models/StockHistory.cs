namespace PharmaCare.Models;

/// <summary>
/// Tracks all stock changes for audit and inventory management.
/// ChangeAmount is negative for deductions, positive for additions.
/// </summary>
public class StockHistory
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int ChangeAmount { get; set; } // negative = deduction
    public string Reason { get; set; } = ""; // Order | Restock | Manual | CSV Import
    public int ChangedBy { get; set; } // UserId
    public DateTime ChangedAt { get; set; } = DateTime.Now;

    public Product Product { get; set; } = null!;
}
