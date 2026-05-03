using PharmaCare.Data;
using PharmaCare.Models;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System;
using System.IO;


using QuestPDF.Infrastructure;

namespace PharmaCare.Services;


/// <summary>
/// Service for generating PDF receipts and bills using QuestPDF.
/// Handles receipt creation, formatting, and file generation.
/// </summary>
public class PDFService
{
    private readonly AppDbContext _context;
    private const string CompanyName = "PharmaCare";
    private const string CompanyPhone = "+1 (555) 123-4567";
    private const string CompanyAddress = "123 Health Street, Medical City, MC 12345";
    private const string CompanyEmail = "support@pharmacare.com";

    public PDFService()
    {
        _context = new AppDbContext();
    }

    /// <summary>
    /// Generate receipt PDF for an order and save to disk.
    /// </summary>
    public async Task<(bool Success, string Message, string? FilePath)> GenerateReceiptAsync(int orderId)
    {
        try
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .ThenInclude(oi => oi.Product)
                .Include(o => o.Customer)
                .Include(o => o.Cashier)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                return (false, "Order not found.", null);

            if (order.Items == null || order.Items.Count == 0)
                return (false, "Order contains no items.", null);

            // Create Bills directory if it doesn't exist
            var billsDirectory = Path.Combine(AppContext.BaseDirectory, "Bills");
            if (!Directory.Exists(billsDirectory))
                Directory.CreateDirectory(billsDirectory);

            // Generate filename with timestamp
            var fileName = $"Receipt_{order.Id}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            var filePath = Path.Combine(billsDirectory, fileName);

            // Generate PDF
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(210, 297); // A4 in millimeters
                    page.Margin(20);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                    page.Content().Column(column =>
                    {
                        // Header
                        column.Item().AlignCenter().Text(CompanyName)
                            .FontSize(18).Bold().FontColor("#2563EB");

                        column.Item().AlignCenter().Text("Official Receipt")
                            .FontSize(14).Bold();

                        column.Item().AlignCenter().Text(CompanyAddress).FontSize(9);
                        column.Item().AlignCenter().Text($"Phone: {CompanyPhone} | Email: {CompanyEmail}").FontSize(9);

                        column.Item().PaddingVertical(10).BorderBottom(1).BorderColor("#E2E8F0");

                        // Receipt Info
                        column.Item().Row(row =>
                        {
                            row.RelativeColumn().Column(col =>
                            {
                                col.Item().Text("Receipt #:").Bold();
                                col.Item().Text(order.Id.ToString());
                            });

                            row.RelativeColumn().Column(col =>
                            {
                                col.Item().Text("Date:").Bold();
                                col.Item().Text(order.CreatedAt.ToString("MMM dd, yyyy HH:mm"));
                            });

                            row.RelativeColumn().Column(col =>
                            {
                                col.Item().Text("Status:").Bold();
                                col.Item().Text(order.Status);
                            });
                        });

                        column.Item().PaddingVertical(5).Text("");

                        // Customer & Cashier Info
                        column.Item().Row(row =>
                        {
                            row.RelativeColumn().Column(col =>
                            {
                                col.Item().Text("Customer:").Bold();
                                col.Item().Text(order.Customer?.FullName ?? "Walk-in");
                            });

                            row.RelativeColumn().Column(col =>
                            {
                                col.Item().Text("Cashier:").Bold();
                                col.Item().Text(order.Cashier?.FullName ?? "Unknown");
                            });
                        });

                        column.Item().PaddingVertical(10).BorderBottom(1).BorderColor("#E2E8F0");

                        // Items Table Header
                        column.Item().Row(row =>
                        {
                            row.RelativeColumn(2).Text("Item").Bold();
                            row.RelativeColumn(1).AlignRight().Text("Qty").Bold();
                            row.RelativeColumn(2).AlignRight().Text("Unit Price").Bold();
                            row.RelativeColumn(2).AlignRight().Text("Subtotal").Bold();
                        });

                        column.Item().PaddingVertical(3).BorderBottom(1).BorderColor("#E2E8F0");

                        // Items
                        foreach (var item in order.Items)
                        {
                            column.Item().Row(row =>
                            {
                                row.RelativeColumn(2).Text(item.Product?.Name ?? "Unknown Product");
                                row.RelativeColumn(1).AlignRight().Text(item.Quantity.ToString());
                                row.RelativeColumn(2).AlignRight().Text($"₱{item.UnitPrice:F2}");
                                row.RelativeColumn(2).AlignRight().Text($"₱{item.Subtotal:F2}");
                            });
                        }

                        column.Item().PaddingVertical(10).BorderBottom(1).BorderColor("#E2E8F0");

                        // Totals
                        column.Item().AlignRight().Row(row =>
                        {
                            row.RelativeColumn(3).Text("Subtotal:").Bold();
                            row.RelativeColumn(1).AlignRight().Text($"₱{order.TotalAmount:F2}").Bold();
                        });

                        if (order.Discount > 0)
                        {
                            column.Item().AlignRight().Row(row =>
                            {
                                row.RelativeColumn(3).Text("Discount:").Bold();
                                row.RelativeColumn(1).AlignRight().Text($"₱{order.Discount:F2}").Bold();
                            });
                        }

                        column.Item().AlignRight().Row(row =>
                        {
                            row.RelativeColumn(3).Text("Total Amount:").Bold().FontSize(12);
                            row.RelativeColumn(1).AlignRight().Text($"₱{order.FinalAmount:F2}").Bold().FontSize(12)
                                .FontColor("#EF4444");
                        });

                        column.Item().PaddingVertical(10).BorderBottom(1).BorderColor("#E2E8F0");

                        // Footer
                        column.Item().PaddingTop(20).AlignCenter().Column(col =>
                        {
                            col.Item().Text("Thank you for your purchase!").Italic();
                            col.Item().Text("PharmaCare - Your Health is Our Priority").FontSize(9).Bold();
                            col.Item().PaddingTop(5).Text($"Generated: {DateTime.Now:MMM dd, yyyy HH:mm:ss}").FontSize(8);
                        });
                    });
                });
            });

            // Save PDF
            document.GeneratePdf(filePath);

            // Update order with PDF path
            order.BillPdfPath = filePath;
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();

            return (true, "Receipt generated successfully.", filePath);
        }
        catch (Exception ex)
        {
            return (false, $"Error generating receipt: {ex.Message}", null);
        }
    }

    /// <summary>
    /// Get all generated receipts for a date range.
    /// </summary>
    public async Task<List<string>> GetReceiptsForDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        try
        {
            var billsDirectory = Path.Combine(AppContext.BaseDirectory, "Bills");
            if (!Directory.Exists(billsDirectory))
                return new List<string>();

            var files = Directory.GetFiles(billsDirectory, "Receipt_*.pdf")
                .Where(f =>
                {
                    var fileInfo = new FileInfo(f);
                    return fileInfo.CreationTime >= startDate && fileInfo.CreationTime <= endDate;
                })
                .ToList();

            return files;
        }
        catch
        {
            return new List<string>();
        }
    }

    /// <summary>
    /// Delete a receipt PDF file.
    /// </summary>
    public async Task<(bool Success, string Message)> DeleteReceiptAsync(string filePath)
    {
        try
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                return (true, "Receipt deleted successfully.");
            }

            return (false, "Receipt file not found.");
        }
        catch (Exception ex)
        {
            return (false, $"Error deleting receipt: {ex.Message}");
        }
    }

    /// <summary>
    /// Open receipt PDF in default viewer.
    /// </summary>
    public async Task<(bool Success, string Message)> OpenReceiptAsync(string filePath)
    {
        try
        {
            if (!File.Exists(filePath))
                return (false, "Receipt file not found.");

            var process = new System.Diagnostics.ProcessStartInfo(filePath)
            {
                UseShellExecute = true
            };
                Process.Start(process);

            return (true, "Receipt opened successfully.");
        }
        catch (Exception ex)
        {
            return (false, $"Error opening receipt: {ex.Message}");
        }
    }
}
