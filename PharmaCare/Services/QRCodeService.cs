using QRCoder;
using System.IO;
using System.Text.Json;

namespace PharmaCare.Services;

/// <summary>
/// Service for generating QR codes for products.
/// QR codes contain JSON-encoded product information (ID, Barcode, Name, Price, Quantity).
/// QR codes are saved as PNG images to the application's QRCodes directory.
/// </summary>
public class QRCodeService
{
    private readonly string _qrCodesDirectory;

    public QRCodeService()
    {
        // Set QR codes directory relative to app directory
        _qrCodesDirectory = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "QRCodes"
        );

        // Create directory if it doesn't exist
        if (!Directory.Exists(_qrCodesDirectory))
            Directory.CreateDirectory(_qrCodesDirectory);
    }

    /// <summary>
    /// Generate a QR code for a product and save it as a PNG file.
    /// Returns the relative file path to the QR code image.
    /// </summary>
    public async Task<string> GenerateQRCodeAsync(int productId, string barcode, string name, decimal price, int quantity)
    {
        try
        {
            // Create JSON payload containing product information
            var qrData = new
            {
                ProductId = productId,
                Barcode = barcode,
                Name = name,
                Price = price,
                Quantity = quantity,
                GeneratedAt = DateTime.Now
            };

            var jsonPayload = JsonSerializer.Serialize(qrData);

            // Generate QR code using QRCoder
            using (var qrGenerator = new QRCodeGenerator())
            {
                var qrCodeData = qrGenerator.CreateQrCode(jsonPayload, QRCodeGenerator.ECCLevel.Q);
                
                using (var qrCode = new PngByteQRCode(qrCodeData))
                {
                    var qrCodeImage = qrCode.GetGraphic(10); // 10 pixels per module

                    // Create file name based on barcode
                    var fileName = $"QR_{barcode}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                    var filePath = Path.Combine(_qrCodesDirectory, fileName);

                    // Save QR code to file
                    await File.WriteAllBytesAsync(filePath, qrCodeImage);

                    // Return relative path for storage in database
                    return Path.Combine("QRCodes", fileName);
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"QR Code generation error: {ex.Message}");
            return string.Empty;
        }
    }

    /// <summary>
    /// Delete QR code file if it exists.
    /// </summary>
    public async Task DeleteQRCodeAsync(string qrCodePath)
    {
        try
        {
            if (string.IsNullOrEmpty(qrCodePath))
                return;

            var fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, qrCodePath);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                await Task.CompletedTask;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"QR Code deletion error: {ex.Message}");
        }
    }

    /// <summary>
    /// Get the full file path to a QR code image.
    /// </summary>
    public string GetQRCodeFullPath(string qrCodeRelativePath)
    {
        if (string.IsNullOrEmpty(qrCodeRelativePath))
            return string.Empty;

        return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, qrCodeRelativePath);
    }
}
