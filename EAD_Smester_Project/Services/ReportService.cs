using EAD_Smester_Project.Data;
using EAD_Smester_Project.Models;
using Microsoft.EntityFrameworkCore;

namespace EAD_Smester_Project.Services;

public sealed class ReportService(AppDbContextFactory dbContextFactory) : IReportService
{
    public decimal GetTotalRevenue(DateTime? fromDate = null, DateTime? toDate = null)
    {
        using var dbContext = dbContextFactory.CreateDbContext();

        var query = dbContext.Orders.AsQueryable();

        if (fromDate.HasValue)
        {
            var startDate = fromDate.Value.Date;
            query = query.Where(o => o.OrderDate >= startDate);
        }

        if (toDate.HasValue)
        {
            var endDate = toDate.Value.Date.AddDays(1);
            query = query.Where(o => o.OrderDate < endDate);
        }

        return query.Sum(o => o.Total);
    }

    public int GetTotalOrders(DateTime? fromDate = null, DateTime? toDate = null)
    {
        using var dbContext = dbContextFactory.CreateDbContext();

        var query = dbContext.Orders.AsQueryable();

        if (fromDate.HasValue)
        {
            var startDate = fromDate.Value.Date;
            query = query.Where(o => o.OrderDate >= startDate);
        }

        if (toDate.HasValue)
        {
            var endDate = toDate.Value.Date.AddDays(1);
            query = query.Where(o => o.OrderDate < endDate);
        }

        return query.Count();
    }

    public decimal GetTotalTax(DateTime? fromDate = null, DateTime? toDate = null)
    {
        using var dbContext = dbContextFactory.CreateDbContext();

        var query = dbContext.Orders.AsQueryable();

        if (fromDate.HasValue)
        {
            var startDate = fromDate.Value.Date;
            query = query.Where(o => o.OrderDate >= startDate);
        }

        if (toDate.HasValue)
        {
            var endDate = toDate.Value.Date.AddDays(1);
            query = query.Where(o => o.OrderDate < endDate);
        }

        return query.Sum(o => o.Tax);
    }

    public IReadOnlyList<ProductSalesInfo> GetBestSellingProducts(int limit = 10, DateTime? fromDate = null, DateTime? toDate = null)
    {
        using var dbContext = dbContextFactory.CreateDbContext();

        var query = dbContext.OrderItems
            .Include(oi => oi.Product)
            .Include(oi => oi.Order)
            .AsQueryable();

        if (fromDate.HasValue)
        {
            var startDate = fromDate.Value.Date;
            query = query.Where(oi => oi.Order != null && oi.Order.OrderDate >= startDate);
        }

        if (toDate.HasValue)
        {
            var endDate = toDate.Value.Date.AddDays(1);
            query = query.Where(oi => oi.Order != null && oi.Order.OrderDate < endDate);
        }

        return query
            .GroupBy(oi => oi.ProductId)
            .Select(g => new ProductSalesInfo
            {
                ProductId = g.Key,
                ProductName = g.First().Product!.Name,
                TotalQuantitySold = g.Sum(oi => oi.Quantity),
                TotalRevenue = g.Sum(oi => oi.SubTotal)
            })
            .OrderByDescending(p => p.TotalQuantitySold)
            .Take(limit)
            .ToList();
    }

    public IReadOnlyList<Product> GetLowStockProducts(int threshold = 20)
    {
        using var dbContext = dbContextFactory.CreateDbContext();

        return dbContext.Products
            .Where(p => p.StockQuantity <= threshold)
            .OrderBy(p => p.StockQuantity)
            .ToList();
    }

    public IReadOnlyList<SalesReport> GetDailySalesReport(int days = 30, DateTime? fromDate = null, DateTime? toDate = null)
    {
        using var dbContext = dbContextFactory.CreateDbContext();

        var query = dbContext.Orders.AsQueryable();

        if (fromDate.HasValue)
        {
            var startDate = fromDate.Value.Date;
            query = query.Where(o => o.OrderDate >= startDate);
        }
        else
        {
            var cutoffDate = DateTime.Now.AddDays(-days).Date;
            query = query.Where(o => o.OrderDate >= cutoffDate);
        }

        if (toDate.HasValue)
        {
            var endDate = toDate.Value.Date.AddDays(1);
            query = query.Where(o => o.OrderDate < endDate);
        }

        return query
            .GroupBy(o => o.OrderDate.Date)
            .Select(g => new SalesReport
            {
                Date = g.Key,
                TotalOrders = g.Count(),
                TotalRevenue = g.Sum(o => o.Total),
                TotalTax = g.Sum(o => o.Tax),
                TotalDiscount = g.Sum(o => o.Discount)
            })
            .OrderByDescending(r => r.Date)
            .ToList();
    }
}
