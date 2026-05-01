using EAD_Smester_Project.Data;
using EAD_Smester_Project.Models;
using Microsoft.EntityFrameworkCore;

namespace EAD_Smester_Project.Services;

public sealed class ProductService(AppDbContextFactory dbContextFactory) : IProductService
{
    public IReadOnlyList<Product> GetProducts(string? searchTerm = null)
    {
        using var dbContext = dbContextFactory.CreateDbContext();

        var query = dbContext.Products.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(p =>
                p.Name.Contains(term) ||
                p.Category.Contains(term) ||
                p.Barcode.Contains(term));
        }

        return query
            .OrderBy(p => p.Name)
            .ToList();
    }

    public Product AddProduct(Product product)
    {
        using var dbContext = dbContextFactory.CreateDbContext();

        var entity = NormalizeAndValidateProduct(dbContext, product, null);
        dbContext.Products.Add(entity);
        dbContext.SaveChanges();

        return entity;
    }

    public Product UpdateProduct(Product product)
    {
        using var dbContext = dbContextFactory.CreateDbContext();

        var existingProduct = dbContext.Products.FirstOrDefault(p => p.Id == product.Id)
            ?? throw new InvalidOperationException("Product not found.");

        var validated = NormalizeAndValidateProduct(dbContext, product, existingProduct.Id);
        existingProduct.Name = validated.Name;
        existingProduct.Category = validated.Category;
        existingProduct.Barcode = validated.Barcode;
        existingProduct.UnitPrice = validated.UnitPrice;
        existingProduct.StockQuantity = validated.StockQuantity;
        existingProduct.ExpiryDate = validated.ExpiryDate;

        dbContext.SaveChanges();

        return existingProduct;
    }

    public void DeleteProduct(int productId)
    {
        using var dbContext = dbContextFactory.CreateDbContext();

        var existingProduct = dbContext.Products.FirstOrDefault(p => p.Id == productId)
            ?? throw new InvalidOperationException("Product not found.");

        dbContext.Products.Remove(existingProduct);
        dbContext.SaveChanges();
    }

    private static Product NormalizeAndValidateProduct(AppDbContext dbContext, Product product, int? existingProductId)
    {
        var name = product.Name.Trim();
        var category = product.Category.Trim();
        var barcode = product.Barcode.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidOperationException("Product name is required.");
        }

        if (string.IsNullOrWhiteSpace(category))
        {
            throw new InvalidOperationException("Product category is required.");
        }

        if (string.IsNullOrWhiteSpace(barcode))
        {
            throw new InvalidOperationException("Barcode is required.");
        }

        if (product.UnitPrice < 0)
        {
            throw new InvalidOperationException("Unit price cannot be negative.");
        }

        if (product.StockQuantity < 0)
        {
            throw new InvalidOperationException("Stock quantity cannot be negative.");
        }

        if (product.ExpiryDate.HasValue && product.ExpiryDate.Value.Date < DateTime.Today)
        {
            throw new InvalidOperationException("Expiry date cannot be in the past.");
        }

        var duplicateBarcode = dbContext.Products.Any(p => p.Barcode == barcode && p.Id != existingProductId);
        if (duplicateBarcode)
        {
            throw new InvalidOperationException("Barcode already exists.");
        }

        return new Product
        {
            Id = product.Id,
            Name = name,
            Category = category,
            Barcode = barcode,
            UnitPrice = product.UnitPrice,
            StockQuantity = product.StockQuantity,
            ExpiryDate = product.ExpiryDate
        };
    }
}
