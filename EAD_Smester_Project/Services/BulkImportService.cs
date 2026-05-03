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
        var csvBarcodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        var existingBarcodes = dbContext.Products
            .Select(p => p.Barcode)
            .AsEnumerable()
            .Select(barcode => NormalizeBarcode(barcode))
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        for (int i = 1; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var rowNumber = i + 1;
            var columns = line.Split(',');
            if (columns.Length < 5)
            {
                throw new InvalidOperationException($"Row {rowNumber}: expected Name, Category, Barcode, UnitPrice, and StockQuantity.");
            }

            var name = columns[0].Trim();
            var category = columns[1].Trim();
            var barcode = columns[2].Trim();
            var normalizedBarcode = NormalizeBarcode(barcode);

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidOperationException($"Row {rowNumber}: product name is required.");
            }

            if (string.IsNullOrWhiteSpace(category))
            {
                throw new InvalidOperationException($"Row {rowNumber}: product category is required.");
            }

            if (string.IsNullOrWhiteSpace(barcode))
            {
                throw new InvalidOperationException($"Row {rowNumber}: barcode is required.");
            }

            if (!csvBarcodes.Add(normalizedBarcode))
            {
                throw new InvalidOperationException($"Row {rowNumber}: duplicate barcode found in CSV file.");
            }

            if (existingBarcodes.Contains(normalizedBarcode))
            {
                throw new InvalidOperationException($"Row {rowNumber}: barcode already exists in database. Bulk upload cannot update existing products.");
            }

            if (!decimal.TryParse(columns[3].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var unitPrice))
            {
                throw new InvalidOperationException($"Row {rowNumber}: unit price is invalid.");
            }

            if (unitPrice < 0)
            {
                throw new InvalidOperationException($"Row {rowNumber}: unit price cannot be negative.");
            }

            if (!int.TryParse(columns[4].Trim(), out var stockQuantity))
            {
                throw new InvalidOperationException($"Row {rowNumber}: stock quantity is invalid.");
            }

            if (stockQuantity < 0)
            {
                throw new InvalidOperationException($"Row {rowNumber}: stock quantity cannot be negative.");
            }

            DateTime? expiryDate = null;
            if (columns.Length > 5 && !string.IsNullOrWhiteSpace(columns[5].Trim()))
            {
                if (!DateTime.TryParse(columns[5].Trim(), out var parsedDate))
                {
                    throw new InvalidOperationException($"Row {rowNumber}: expiry date is invalid.");
                }

                if (parsedDate.Date < DateTime.Today)
                {
                    throw new InvalidOperationException($"Row {rowNumber}: expiry date cannot be in the past.");
                }

                expiryDate = parsedDate;
            }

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

            importedCount++;
        }

        dbContext.SaveChanges();
        return importedCount;
    }

    private static string NormalizeBarcode(string? barcode)
    {
        return (barcode ?? string.Empty).Trim().ToUpperInvariant();
    }
}
