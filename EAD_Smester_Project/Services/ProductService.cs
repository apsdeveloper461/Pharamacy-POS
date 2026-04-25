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

        var entity = new Product
        {
            Name = product.Name.Trim(),
            Category = product.Category.Trim(),
            Barcode = product.Barcode.Trim(),
            UnitPrice = product.UnitPrice,
            StockQuantity = product.StockQuantity,
            ExpiryDate = product.ExpiryDate
        };

        dbContext.Products.Add(entity);
        dbContext.SaveChanges();

        return entity;
    }

    public Product UpdateProduct(Product product)
    {
        using var dbContext = dbContextFactory.CreateDbContext();

        var existingProduct = dbContext.Products.FirstOrDefault(p => p.Id == product.Id)
            ?? throw new InvalidOperationException("Product not found.");

        existingProduct.Name = product.Name.Trim();
        existingProduct.Category = product.Category.Trim();
        existingProduct.Barcode = product.Barcode.Trim();
        existingProduct.UnitPrice = product.UnitPrice;
        existingProduct.StockQuantity = product.StockQuantity;
        existingProduct.ExpiryDate = product.ExpiryDate;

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
}
