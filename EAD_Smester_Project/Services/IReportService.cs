using EAD_Smester_Project.Models;

namespace EAD_Smester_Project.Services;

public interface IReportService
{
    decimal GetTotalRevenue(DateTime? fromDate = null, DateTime? toDate = null);
    int GetTotalOrders(DateTime? fromDate = null, DateTime? toDate = null);
    decimal GetTotalTax(DateTime? fromDate = null, DateTime? toDate = null);
    IReadOnlyList<ProductSalesInfo> GetBestSellingProducts(int limit = 10, DateTime? fromDate = null, DateTime? toDate = null);
    IReadOnlyList<Product> GetLowStockProducts(int threshold = 20);
    IReadOnlyList<SalesReport> GetDailySalesReport(int days = 30, DateTime? fromDate = null, DateTime? toDate = null);
}
