using PharmaCare.Data;
using PharmaCare.Helpers;
using PharmaCare.Models;
using PharmaCare.Repositories;

namespace PharmaCare.Services;

/// <summary>
/// Business logic service for order and billing operations.
/// Handles order creation, validation, payment processing, and billing.
/// </summary>
public class OrderService
{
        private readonly OrderRepository _orderRepository;
        private readonly ProductRepository _productRepository;
        private readonly AppDbContext _context;

        public OrderService()
        {
            _context = new AppDbContext();
            _orderRepository = new OrderRepository(_context);
            _productRepository = new ProductRepository(_context);
        }

        // Dependency injection constructor (for testing)
        public OrderService(OrderRepository orderRepository, ProductRepository productRepository, AppDbContext context)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _context = context;
        }

        /// <summary>
        /// Get all orders for a customer.
        /// </summary>
        public async Task<List<Order>> GetCustomerOrdersAsync(int customerId)
        {
            return await _orderRepository.FindAsync(o => o.CustomerId == customerId && o.Status != "Cancelled");
        }

        /// <summary>
        /// Create a new order with items.
        /// </summary>
        public async Task<(bool Success, string Message, Order? Order)> CreateOrderAsync(
            int customerId,
            List<(int ProductId, int Quantity)> items,
            decimal discount = 0,
            string? notes = null)
        {
            try
            {
                if (items == null || items.Count == 0)
                    return (false, "Order must contain at least one item.", null);

                if (discount < 0)
                    return (false, "Discount cannot be negative.", null);

                var order = new Order
                {
                    CashierId = SessionManager.CurrentUserId,
                    CustomerId = customerId,
                    TotalAmount = 0,
                    Discount = discount,
                    FinalAmount = 0,
                    Status = "Pending",
                    CreatedAt = DateTime.Now
                };

                decimal subtotal = 0;

                // Add items to order
                foreach (var (productId, quantity) in items)
                {
                    var product = await _productRepository.GetByIdAsync(productId);
                    if (product == null)
                        return (false, $"Product with ID {productId} not found.", null);

                    if (product.Stock < quantity)
                        return (false, $"Insufficient stock for {product.Name}. Available: {product.Stock}, Requested: {quantity}", null);

                    var orderItem = new OrderItem
                    {
                        ProductId = productId,
                        Quantity = quantity,
                        UnitPrice = product.Price,
                        Subtotal = product.Price * quantity
                    };

                    order.Items.Add(orderItem);
                    subtotal += orderItem.Subtotal;

                    // Update product stock
                    product.Stock -= quantity;
                    await _productRepository.UpdateAsync(product);
                }

                // Calculate totals
                order.TotalAmount = subtotal;
                order.FinalAmount = subtotal - discount;

                // Save order
                await _orderRepository.AddAsync(order);
                await _orderRepository.SaveAsync();

                return (true, "Order created successfully.", order);
            }
            catch (Exception ex)
            {
                return (false, $"Error creating order: {ex.Message}", null);
            }
        }

        /// <summary>
        /// Update order status (Pending | Completed | Cancelled).
        /// </summary>
        public async Task<(bool Success, string Message)> UpdateOrderStatusAsync(
            int orderId,
            string status)
        {
            try
            {
                var order = await _orderRepository.GetByIdAsync(orderId);
                if (order == null)
                    return (false, "Order not found.");

                if (status != "Pending" && status != "Completed" && status != "Cancelled")
                    return (false, "Invalid status. Valid options: Pending, Completed, Cancelled");

                order.Status = status;

                await _orderRepository.UpdateAsync(order);
                await _orderRepository.SaveAsync();

                return (true, "Order status updated successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error updating order: {ex.Message}");
            }
        }

        /// <summary>
        /// Get all orders for current period (for daily settlement).
        /// </summary>
        public async Task<List<Order>> GetTodaysOrdersAsync()
        {
            var today = DateTime.Now.Date;
            return await _orderRepository.FindAsync(o =>
                o.Status != "Cancelled" &&
                o.CreatedAt >= today &&
                o.CreatedAt < today.AddDays(1)
            );
        }

        /// <summary>
        /// Calculate total revenue for a period.
        /// </summary>
        public async Task<decimal> GetRevenueAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                var orders = await _orderRepository.FindAsync(o =>
                    o.Status == "Completed" &&
                    o.CreatedAt >= startDate &&
                    o.CreatedAt <= endDate
                );

                return orders.Sum(o => o.FinalAmount);
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// Cancel an order (mark as Cancelled and restore stock).
        /// </summary>
        public async Task<(bool Success, string Message)> CancelOrderAsync(int orderId)
        {
            try
            {
                var order = await _orderRepository.GetByIdAsync(orderId);
                if (order == null)
                    return (false, "Order not found.");

                if (order.Status == "Completed")
                    return (false, "Cannot cancel completed orders.");

                // Restore stock
                foreach (var item in order.Items)
                {
                    var product = await _productRepository.GetByIdAsync(item.ProductId);
                    if (product != null)
                    {
                        product.Stock += item.Quantity;
                        await _productRepository.UpdateAsync(product);
                    }
                }

                // Mark as cancelled
                order.Status = "Cancelled";
                await _orderRepository.UpdateAsync(order);
                await _orderRepository.SaveAsync();

                return (true, "Order cancelled successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error cancelling order: {ex.Message}");
            }
        }

        /// <summary>
        /// Get sales summary for dashboard.
        /// </summary>
        public async Task<(decimal TotalRevenue, int TotalOrders, decimal AverageOrderValue)> GetSalesSummaryAsync()
        {
            try
            {
                var orders = await _orderRepository.FindAsync(o => o.Status == "Completed");
            
                var totalRevenue = orders.Sum(o => o.FinalAmount);
                var totalOrders = orders.Count;
                var avgOrderValue = totalOrders > 0 ? totalRevenue / totalOrders : 0;

                return (totalRevenue, totalOrders, avgOrderValue);
            }
            catch
            {
                return (0, 0, 0);
            }
        }
    }
