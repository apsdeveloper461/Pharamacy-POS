using Microsoft.EntityFrameworkCore;
using PharmaCare.Data;
using PharmaCare.Models;

namespace PharmaCare.Repositories;

/// <summary>
/// Product-specific repository for product management.
/// Extends generic BaseRepository with additional product queries.
/// </summary>
public class ProductRepository : BaseRepository<Product>
{
    private readonly new AppDbContext _context;

    public ProductRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    /// <summary>
    /// Find product by barcode (unique identifier).
    /// </summary>
    public async Task<Product?> GetByBarcodeAsync(string barcode)
    {
        return await _context.Products
            .FirstOrDefaultAsync(p => p.Barcode == barcode && p.IsActive);
    }

    /// <summary>
    /// Search products by name or category.
    /// </summary>
    public async Task<List<Product>> SearchAsync(string searchTerm)
    {
        return await _context.Products
            .Where(p => p.IsActive && (
                p.Name.Contains(searchTerm) ||
                p.Category.Contains(searchTerm) ||
                p.Barcode.Contains(searchTerm)
            ))
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    /// <summary>
    /// Get products expiring within specified days.
    /// </summary>
    public async Task<List<Product>> GetExpiringProductsAsync(int daysThreshold = 30)
    {
        var expiryDate = DateTime.Now.AddDays(daysThreshold);
        return await _context.Products
            .Where(p => p.IsActive && p.ExpiryDate <= expiryDate && p.ExpiryDate > DateTime.Now)
            .OrderBy(p => p.ExpiryDate)
            .ToListAsync();
    }

    /// <summary>
    /// Get low stock products.
    /// </summary>
    public async Task<List<Product>> GetLowStockProductsAsync(int threshold = 10)
    {
        return await _context.Products
            .Where(p => p.IsActive && p.Stock <= threshold)
            .OrderBy(p => p.Stock)
            .ToListAsync();
    }

    /// <summary>
    /// Get products by category.
    /// </summary>
    public async Task<List<Product>> GetByCategoryAsync(string category)
    {
        return await _context.Products
            .Where(p => p.IsActive && p.Category == category)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }
}
