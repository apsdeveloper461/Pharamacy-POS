using EAD_Smester_Project.Models;

namespace EAD_Smester_Project.Services;

public interface IOrderService
{
    Order CreateOrder(int userId, List<OrderItem> cartItems, decimal discount = 0);
}
