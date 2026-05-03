using PharmaCare.Data;
using PharmaCare.Models;

namespace PharmaCare.Repositories;

/// <summary>
/// Order-specific repository for order management.
/// Extends generic BaseRepository with additional order queries.
/// </summary>
public class OrderRepository : BaseRepository<Order>
{
    public OrderRepository(AppDbContext context) : base(context)
    {
    }

    /// <summary>
    /// Get all orders for a customer.
    /// </summary>
    public async Task<List<Order>> GetCustomerOrdersAsync(int customerId)
    {
        return await FindAsync(o => o.CustomerId == customerId && o.Status != "Cancelled");
    }

    /// <summary>
    /// Get today's orders.
    /// </summary>
    public async Task<List<Order>> GetTodaysOrdersAsync()
    {
        var today = DateTime.Now.Date;
        return await FindAsync(o =>
            o.Status != "Cancelled" &&
            o.CreatedAt >= today &&
            o.CreatedAt < today.AddDays(1)
        );
    }

    /// <summary>
    /// Get completed orders for a date range.
    /// </summary>
    public async Task<List<Order>> GetCompletedOrdersAsync(DateTime startDate, DateTime endDate)
    {
        return await FindAsync(o =>
            o.Status == "Completed" &&
            o.CreatedAt >= startDate &&
            o.CreatedAt <= endDate
        );
    }
}
