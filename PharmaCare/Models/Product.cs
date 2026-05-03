namespace PharmaCare.Models;

/// <summary>
/// Represents a pharmacy product with pricing, stock, and auto-generated QR code.
/// Supports soft delete via IsActive flag.
/// </summary>
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string Manufacturer { get; set; } = "";
    public string Barcode { get; set; } = ""; // unique
    public string? ImagePath { get; set; }
    public string? QRCodePath { get; set; } // auto-generated on save
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<StockHistory> StockHistories { get; set; } = new List<StockHistory>();
}
