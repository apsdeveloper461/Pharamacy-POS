using EAD_Smester_Project.Data;
using EAD_Smester_Project.Models;
using System.Globalization;
using System.IO;

namespace EAD_Smester_Project.Services;

public sealed class BulkImportService(AppDbContextFactory dbContextFactory) : IBulkImportService
{
    public int ImportProductsFromCsv(string csvFilePath)
    {
        if (!File.Exists(csvFilePath))
        {
            throw new FileNotFoundException("CSV file not found.");
        }

        var lines = File.ReadAllLines(csvFilePath);
        if (lines.Length < 2)
        {
            throw new InvalidOperationException("CSV file must contain header and at least one data row.");
        }

        using var dbContext = dbContextFactory.CreateDbContext();
        var importedCount = 0;

        for (int i = 1; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var columns = line.Split(',');
            if (columns.Length < 5)
            {
                continue;
            }

            var name = columns[0].Trim();
            var category = columns[1].Trim();
            var barcode = columns[2].Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(category) || string.IsNullOrWhiteSpace(barcode))
            {
                continue;
            }

            if (!decimal.TryParse(columns[3].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var unitPrice) || unitPrice < 0)
            {
                continue;
            }

            if (!int.TryParse(columns[4].Trim(), out var stockQuantity) || stockQuantity < 0)
            {
                continue;
            }

            DateTime? expiryDate = null;
            if (columns.Length > 5 && !string.IsNullOrWhiteSpace(columns[5].Trim()))
            {
                if (DateTime.TryParse(columns[5].Trim(), out var parsedDate) && parsedDate.Date >= DateTime.Today)
                {
                    expiryDate = parsedDate;
                }
                else
                {
                    continue;
                }
            }

            var existingProduct = dbContext.Products.FirstOrDefault(p => p.Barcode == barcode);
            if (existingProduct is not null)
            {
                existingProduct.Name = name;
                existingProduct.Category = category;
                existingProduct.UnitPrice = unitPrice;
                existingProduct.StockQuantity += stockQuantity;
                existingProduct.ExpiryDate = expiryDate;
                dbContext.Products.Update(existingProduct);
            }
            else
            {
                var newProduct = new Product
                {
                    Name = name,
                    Category = category,
                    Barcode = barcode,
                    UnitPrice = unitPrice,
                    StockQuantity = stockQuantity,
                    ExpiryDate = expiryDate
                };
                dbContext.Products.Add(newProduct);
            }

            importedCount++;
        }

        dbContext.SaveChanges();
        return importedCount;
    }
}
