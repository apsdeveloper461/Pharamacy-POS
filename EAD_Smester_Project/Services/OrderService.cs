using EAD_Smester_Project.Data;
using EAD_Smester_Project.Models;
using Microsoft.EntityFrameworkCore;

namespace EAD_Smester_Project.Services;

public sealed class OrderService(AppDbContextFactory dbContextFactory) : IOrderService
{
    private const decimal TaxRate = 0.17m;

    public Order CreateOrder(int userId, List<OrderItem> cartItems, decimal discount = 0)
    {
        if (cartItems == null || cartItems.Count == 0)
        {
            throw new InvalidOperationException("Cart is empty. Cannot create order.");
        }

        using var dbContext = dbContextFactory.CreateDbContext();

        using var transaction = dbContext.Database.BeginTransaction();

        var subtotal = cartItems.Sum(item => item.SubTotal);
        var tax = subtotal * TaxRate;
        var finalTotal = subtotal + tax - discount;

        var order = new Order
        {
            OrderDate = DateTime.Now,
            UserId = userId,
            SubTotal = subtotal,
            Discount = discount,
            Tax = tax,
            Total = finalTotal
        };

        dbContext.Orders.Add(order);
        dbContext.SaveChanges();

        foreach (var cartItem in cartItems)
        {
            var product = dbContext.Products.FirstOrDefault(p => p.Id == cartItem.ProductId)
                ?? throw new InvalidOperationException($"Product with ID {cartItem.ProductId} not found.");

            if (product.StockQuantity < cartItem.Quantity)
            {
                throw new InvalidOperationException($"Insufficient stock for {product.Name}. Available: {product.StockQuantity}, Requested: {cartItem.Quantity}");
            }

            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                ProductId = cartItem.ProductId,
                Quantity = cartItem.Quantity,
                UnitPrice = product.UnitPrice,
                SubTotal = cartItem.Quantity * product.UnitPrice
            };

            dbContext.OrderItems.Add(orderItem);

            product.StockQuantity -= cartItem.Quantity;
            dbContext.Products.Update(product);
        }

        dbContext.SaveChanges();
        transaction.Commit();

        dbContext.Entry(order).Reload();
        dbContext.Entry(order).Collection(o => o.OrderItems).Load();

        foreach (var item in order.OrderItems)
        {
            dbContext.Entry(item).Reference(oi => oi.Product).Load();
        }

        return order;
    }
}
