using EAD_Smester_Project.Data;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace EAD_Smester_Project.Services;

public sealed class PdfService(AppDbContextFactory dbContextFactory) : IPdfService
{
    public string GenerateOrderPdf(int orderId, string outputDirectory)
    {
        using var dbContext = dbContextFactory.CreateDbContext();

        var order = dbContext.Orders
            .Include(o => o.User)
            .ThenInclude(u => u!.Role)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .FirstOrDefault(o => o.Id == orderId)
            ?? throw new InvalidOperationException("Order not found.");

        if (!Directory.Exists(outputDirectory))
        {
            Directory.CreateDirectory(outputDirectory);
        }

        var fileName = $"Invoice_{orderId:D6}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
        var filePath = Path.Combine(outputDirectory, fileName);

        var document = new Document(PageSize.A4, 40, 40, 60, 60);
        var writer = PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
        document.Open();

        var titleFont = FontFactory.GetFont("Arial", 20, Font.BOLD);
        var headerFont = FontFactory.GetFont("Arial", 12, Font.BOLD);
        var normalFont = FontFactory.GetFont("Arial", 10);

        document.Add(new Paragraph("PHARMACY POS INVOICE", titleFont) { Alignment = Element.ALIGN_CENTER });
        document.Add(new Paragraph($"Order #: {orderId:D6}", normalFont));
        document.Add(new Paragraph($"Date: {order.OrderDate:yyyy-MM-dd HH:mm:ss}", normalFont));
        document.Add(new Paragraph($"Cashier: {order.User?.Username}", normalFont));
        document.Add(new Paragraph());

        var table = new PdfPTable(4) { WidthPercentage = 100 };
        table.SetWidths(new float[] { 40, 15, 15, 15 });

        var headerCell = new PdfPCell(new Phrase("Product", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY };
        table.AddCell(headerCell);
        table.AddCell(new PdfPCell(new Phrase("Qty", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
        table.AddCell(new PdfPCell(new Phrase("Unit Price", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
        table.AddCell(new PdfPCell(new Phrase("Subtotal", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });

        foreach (var item in order.OrderItems)
        {
            table.AddCell(new PdfPCell(new Phrase(item.Product?.Name ?? "Unknown", normalFont)));
            table.AddCell(new PdfPCell(new Phrase(item.Quantity.ToString(), normalFont)) { HorizontalAlignment = Element.ALIGN_RIGHT });
            table.AddCell(new PdfPCell(new Phrase(item.UnitPrice.ToString("C"), normalFont)) { HorizontalAlignment = Element.ALIGN_RIGHT });
            table.AddCell(new PdfPCell(new Phrase(item.SubTotal.ToString("C"), normalFont)) { HorizontalAlignment = Element.ALIGN_RIGHT });
        }

        document.Add(table);
        document.Add(new Paragraph());

        var summaryTable = new PdfPTable(2) { WidthPercentage = 50, HorizontalAlignment = Element.ALIGN_RIGHT };
        summaryTable.SetWidths(new float[] { 50, 50 });

        summaryTable.AddCell(new PdfPCell(new Phrase("Subtotal:", headerFont)) { Border = 0 });
        summaryTable.AddCell(new PdfPCell(new Phrase(order.SubTotal.ToString("C"), normalFont)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });

        summaryTable.AddCell(new PdfPCell(new Phrase("Tax (17%):", headerFont)) { Border = 0 });
        summaryTable.AddCell(new PdfPCell(new Phrase(order.Tax.ToString("C"), normalFont)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });

        if (order.Discount > 0)
        {
            summaryTable.AddCell(new PdfPCell(new Phrase("Discount:", headerFont)) { Border = 0 });
            summaryTable.AddCell(new PdfPCell(new Phrase(order.Discount.ToString("C"), normalFont)) { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT });
        }

        summaryTable.AddCell(new PdfPCell(new Phrase("TOTAL:", headerFont)) { Border = 0, BackgroundColor = BaseColor.LIGHT_GRAY });
        summaryTable.AddCell(new PdfPCell(new Phrase(order.Total.ToString("C"), headerFont)) { Border = 0, BackgroundColor = BaseColor.LIGHT_GRAY, HorizontalAlignment = Element.ALIGN_RIGHT });

        document.Add(summaryTable);
        document.Add(new Paragraph());
        document.Add(new Paragraph("Thank you for your purchase!", normalFont) { Alignment = Element.ALIGN_CENTER });

        document.Close();
        writer.Close();

        return filePath;
    }
}
