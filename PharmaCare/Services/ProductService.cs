using PharmaCare.Data;
using PharmaCare.Models;
using PharmaCare.Repositories;

namespace PharmaCare.Services;

/// <summary>
/// Business logic service for product management.
/// Handles CRUD operations, validation, and QR code generation.
/// </summary>
public class ProductService
{
    private readonly ProductRepository _productRepository;
    private readonly QRCodeService _qrCodeService;

    public ProductService()
    {
        var context = new AppDbContext();
        _productRepository = new ProductRepository(context);
        _qrCodeService = new QRCodeService();
    }

    // Dependency injection constructor (for testing)
    public ProductService(ProductRepository productRepository, QRCodeService qrCodeService)
    {
        _productRepository = productRepository;
        _qrCodeService = qrCodeService;
    }

    /// <summary>
    /// Get all active products.
    /// </summary>
    public async Task<List<Product>> GetAllProductsAsync()
    {
        return await _productRepository.GetAllAsync();
    }

    /// <summary>
    /// Get product by ID.
    /// </summary>
    public async Task<Product?> GetProductByIdAsync(int id)
    {
        return await _productRepository.GetByIdAsync(id);
    }

    /// <summary>
    /// Get product by barcode.
    /// </summary>
    public async Task<Product?> GetProductByBarcodeAsync(string barcode)
    {
        return await _productRepository.GetByBarcodeAsync(barcode);
    }

    /// <summary>
    /// Search products by name, category, or barcode.
    /// </summary>
    public async Task<List<Product>> SearchProductsAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await GetAllProductsAsync();

        return await _productRepository.SearchAsync(searchTerm.Trim());
    }

    /// <summary>
    /// Get products expiring within specified days.
    /// </summary>
    public async Task<List<Product>> GetExpiringProductsAsync(int daysThreshold = 30)
    {
        return await _productRepository.GetExpiringProductsAsync(daysThreshold);
    }

    /// <summary>
    /// Get low stock products.
    /// </summary>
    public async Task<List<Product>> GetLowStockProductsAsync(int threshold = 10)
    {
        return await _productRepository.GetLowStockProductsAsync(threshold);
    }

    /// <summary>
    /// Get products by category.
    /// </summary>
    public async Task<List<Product>> GetProductsByCategoryAsync(string category)
    {
        return await _productRepository.GetByCategoryAsync(category);
    }

    /// <summary>
    /// Add a new product with QR code generation.
    /// </summary>
    public async Task<(bool Success, string Message, Product? Product)> AddProductAsync(
        string name, string category, string manufacturer, string barcode,
        decimal price, int quantity, DateTime expiryDate)
    {
        try
        {
            // Check if barcode already exists
            var existingProduct = await _productRepository.GetByBarcodeAsync(barcode);
            if (existingProduct != null)
                return (false, "Product with this barcode already exists.", null);

            var product = new Product
            {
                Name = name,
                Category = category,
                Manufacturer = manufacturer,
                Barcode = barcode,
                Price = price,
                Stock = quantity,
                ExpiryDate = expiryDate,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            // Generate QR code
            var qrCodePath = await _qrCodeService.GenerateQRCodeAsync(
                product.Id, barcode, name, price, quantity
            );
            product.QRCodePath = qrCodePath;

            // Add to database
            await _productRepository.AddAsync(product);
            await _productRepository.SaveAsync();

            return (true, "Product added successfully.", product);
        }
        catch (Exception ex)
        {
            return (false, $"Error adding product: {ex.Message}", null);
        }
    }

    /// <summary>
    /// Update an existing product and regenerate QR code.
    /// </summary>
    public async Task<(bool Success, string Message)> UpdateProductAsync(
        int productId, string name, string category, string manufacturer,
        string barcode, decimal price, int quantity, DateTime expiryDate)
    {
        try
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null)
                return (false, "Product not found.");

            // Check if new barcode conflicts with another product
            if (product.Barcode != barcode)
            {
                var existingProduct = await _productRepository.GetByBarcodeAsync(barcode);
                if (existingProduct != null)
                    return (false, "Another product with this barcode already exists.");
            }

            // Delete old QR code
            if (!string.IsNullOrEmpty(product.QRCodePath))
                await _qrCodeService.DeleteQRCodeAsync(product.QRCodePath);

            // Update product properties
            product.Name = name;
            product.Category = category;
            product.Manufacturer = manufacturer;
            product.Barcode = barcode;
            product.Price = price;
            product.Stock = quantity;
            product.ExpiryDate = expiryDate;

            // Generate new QR code
            var qrCodePath = await _qrCodeService.GenerateQRCodeAsync(
                productId, barcode, name, price, quantity
            );
            product.QRCodePath = qrCodePath;

            await _productRepository.UpdateAsync(product);
            await _productRepository.SaveAsync();

            return (true, "Product updated successfully.");
        }
        catch (Exception ex)
        {
            return (false, $"Error updating product: {ex.Message}");
        }
    }

    /// <summary>
    /// Soft delete a product (mark as inactive).
    /// </summary>
    public async Task<(bool Success, string Message)> DeleteProductAsync(int productId)
    {
        try
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null)
                return (false, "Product not found.");

            // Delete QR code file
            if (!string.IsNullOrEmpty(product.QRCodePath))
                await _qrCodeService.DeleteQRCodeAsync(product.QRCodePath);

            // Soft delete
            product.IsActive = false;
            await _productRepository.UpdateAsync(product);
            await _productRepository.SaveAsync();

            return (true, "Product deleted successfully.");
        }
        catch (Exception ex)
        {
            return (false, $"Error deleting product: {ex.Message}");
        }
    }

    /// <summary>
    /// Update product stock quantity.
    /// </summary>
    public async Task<(bool Success, string Message)> UpdateStockAsync(int productId, int newQuantity)
    {
        try
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null)
                return (false, "Product not found.");

            product.Stock = newQuantity;
            await _productRepository.UpdateAsync(product);
            await _productRepository.SaveAsync();

            return (true, "Stock updated successfully.");
        }
        catch (Exception ex)
        {
            return (false, $"Error updating stock: {ex.Message}");
        }
    }
}
