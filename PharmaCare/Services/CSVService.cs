using CsvHelper;
using PharmaCare.Models;
using PharmaCare.Services;
using System.Globalization;
using System.IO;

namespace PharmaCare.Services;

/// <summary>
/// Service for importing products from CSV files.
/// CSV format: Name,Category,Manufacturer,Barcode,Price,Stock,ExpiryDate
/// </summary>
public class CSVService
{
    private readonly ProductService _productService;
    private readonly List<string> _importErrors = new();

    public CSVService()
    {
        _productService = new ProductService();
    }

    /// <summary>
    /// Import products from a CSV file.
    /// Returns (success, message, importedCount, errorCount)
    /// </summary>
    public async Task<(bool Success, string Message, int ImportedCount, int ErrorCount)> ImportProductsAsync(string filePath)
    {
        _importErrors.Clear();

        if (!File.Exists(filePath))
            return (false, "File not found.", 0, 0);

        if (!filePath.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            return (false, "Please select a CSV file.", 0, 0);

        try
        {
            int importedCount = 0;
            int errorCount = 0;
            int lineNumber = 0;

            using (var reader = new StreamReader(filePath))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                csv.Context.RegisterClassMap<ProductCSVMap>();
                var records = csv.GetRecordsAsync<ProductCSVRecord>();

                await foreach (var record in records)
                {
                    lineNumber++;

                    // Validate record
                    var validationResult = ValidateProductRecord(record, lineNumber);
                    if (!validationResult.IsValid)
                    {
                        _importErrors.Add(validationResult.ErrorMessage);
                        errorCount++;
                        continue;
                    }

                    // Try to import product
                    try
                    {
                        var (success, message, _) = await _productService.AddProductAsync(
                            record.Name!,
                            record.Category!,
                            record.Manufacturer!,
                            record.Barcode!,
                            record.Price,
                            record.Stock,
                            record.ExpiryDate
                        );

                        if (success)
                        {
                            importedCount++;
                        }
                        else
                        {
                            _importErrors.Add($"Line {lineNumber}: {message}");
                            errorCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        _importErrors.Add($"Line {lineNumber}: {ex.Message}");
                        errorCount++;
                    }
                }
            }

            string resultMessage = $"Import completed. {importedCount} products imported, {errorCount} errors.";
            
            if (_importErrors.Count > 0)
                resultMessage += $"\n\nFirst 10 errors:\n" + string.Join("\n", _importErrors.Take(10));

            return (true, resultMessage, importedCount, errorCount);
        }
        catch (Exception ex)
        {
            return (false, $"Import failed: {ex.Message}", 0, 0);
        }
    }

    /// <summary>
    /// Validate a product CSV record.
    /// </summary>
    private (bool IsValid, string ErrorMessage) ValidateProductRecord(ProductCSVRecord record, int lineNumber)
    {
        if (string.IsNullOrWhiteSpace(record.Name))
            return (false, $"Line {lineNumber}: Product name is required.");

        if (string.IsNullOrWhiteSpace(record.Barcode))
            return (false, $"Line {lineNumber}: Barcode is required.");

        if (record.Price <= 0)
            return (false, $"Line {lineNumber}: Price must be greater than 0.");

        if (record.Stock < 0)
            return (false, $"Line {lineNumber}: Stock cannot be negative.");

        if (record.ExpiryDate <= DateTime.Now)
            return (false, $"Line {lineNumber}: Expiry date must be in the future.");

        return (true, "");
    }

    /// <summary>
    /// Get import errors from the last import operation.
    /// </summary>
    public List<string> GetImportErrors() => new(_importErrors);

    /// <summary>
    /// Generate a sample CSV template file.
    /// </summary>
    public static string GenerateSampleCSV()
    {
        var samples = new[]
        {
            "Name,Category,Manufacturer,Barcode,Price,Stock,ExpiryDate",
            "Aspirin,Pain Relief,Bayer,1234567890,5.99,100,2026-12-31",
            "Paracetamol,Pain Relief,GSK,1234567891,4.99,150,2026-12-31",
            "Ibuprofen,Pain Relief,Pfizer,1234567892,6.99,80,2026-12-31",
            "Amoxicillin,Antibiotics,Novartis,1234567893,15.99,50,2025-12-31"
        };

        return string.Join("\n", samples);
    }
}

/// <summary>
/// CSV record mapping for product import.
/// </summary>
public class ProductCSVRecord
{
    public string? Name { get; set; }
    public string? Category { get; set; }
    public string? Manufacturer { get; set; }
    public string? Barcode { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public DateTime ExpiryDate { get; set; }
}

/// <summary>
/// CsvHelper class map for ProductCSVRecord.
/// </summary>
public class ProductCSVMap : CsvHelper.Configuration.ClassMap<ProductCSVRecord>
{
    public ProductCSVMap()
    {
        Map(m => m.Name).Name("Name");
        Map(m => m.Category).Name("Category");
        Map(m => m.Manufacturer).Name("Manufacturer");
        Map(m => m.Barcode).Name("Barcode");
        Map(m => m.Price).Name("Price");
        Map(m => m.Stock).Name("Stock");
        Map(m => m.ExpiryDate).Name("ExpiryDate");
    }
}
