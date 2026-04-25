using EAD_Smester_Project.Data;
using EAD_Smester_Project.Models;
using Microsoft.EntityFrameworkCore;

namespace EAD_Smester_Project.Services;

public interface IOrderHistoryService
{
    IReadOnlyList<Order> GetRecentOrders(int limit = 20);
    Order? GetOrderById(int orderId);
}
