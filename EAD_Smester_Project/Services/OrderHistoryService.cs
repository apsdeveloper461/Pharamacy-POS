using EAD_Smester_Project.Data;
using EAD_Smester_Project.Models;
using Microsoft.EntityFrameworkCore;

namespace EAD_Smester_Project.Services;

public sealed class OrderHistoryService(AppDbContextFactory dbContextFactory) : IOrderHistoryService
{
    public IReadOnlyList<Order> GetRecentOrders(int limit = 20)
    {
        using var dbContext = dbContextFactory.CreateDbContext();

        return dbContext.Orders
            .Include(o => o.User)
            .ThenInclude(u => u!.Role)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .OrderByDescending(o => o.OrderDate)
            .Take(limit)
            .ToList();
    }

    public Order? GetOrderById(int orderId)
    {
        using var dbContext = dbContextFactory.CreateDbContext();

        return dbContext.Orders
            .Include(o => o.User)
            .ThenInclude(u => u!.Role)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .FirstOrDefault(o => o.Id == orderId);
    }
}
