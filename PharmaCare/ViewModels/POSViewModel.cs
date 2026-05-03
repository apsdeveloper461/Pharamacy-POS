using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PharmaCare.Helpers;
using PharmaCare.Models;
using PharmaCare.Services;
using System.Collections.ObjectModel;

namespace PharmaCare.ViewModels;

/// <summary>
/// ViewModel for Point-of-Sale (POS) billing interface (Cashier role).
/// Handles product selection, cart management, discount calculation, and order processing.
/// </summary>
public partial class POSViewModel : BaseViewModel
{
    private readonly ProductService _productService;
    private readonly OrderService _orderService;
    private readonly PDFService _pdfService;

    [ObservableProperty]
    private ObservableCollection<Product> availableProducts = new();

    [ObservableProperty]
    private ObservableCollection<CartItem> cartItems = new();

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private Product? selectedProduct = null;

    [ObservableProperty]
    private int selectedQuantity = 1;

    [ObservableProperty]
    private decimal subtotal = 0;

    [ObservableProperty]
    private decimal discountAmount = 0;

    [ObservableProperty]
    private decimal discountPercent = 0;

    [ObservableProperty]
    private decimal finalAmount = 0;

    [ObservableProperty]
    private string paymentMethod = "Cash";

    [ObservableProperty]
    private decimal amountReceived = 0;

    [ObservableProperty]
    private decimal change = 0;

    [ObservableProperty]
    private bool isProcessing = false;

    [ObservableProperty]
    private bool showPaymentDialog = false;

    [ObservableProperty]
    private bool orderCompleted = false;

    [ObservableProperty]
    private Order? lastOrder = null;

    public POSViewModel()
    {
        _productService = new ProductService();
        _orderService = new OrderService();
        _pdfService = new PDFService();
        _ = LoadProductsAsync();
    }

    /// <summary>
    /// Load all available products for sale.
    /// </summary>
    [RelayCommand]
    public async Task LoadProductsAsync()
    {
        try
        {
            var products = await _productService.GetAllProductsAsync();
            AvailableProducts = new ObservableCollection<Product>(products.Where(p => p.Stock > 0));
        }
        catch (Exception ex)
        {
            NotificationService.ShowError("Error", $"Error loading products: {ex.Message}");
        }
    }

    /// <summary>
    /// Search for products by name.
    /// </summary>
    [RelayCommand]
    public async Task SearchProductsAsync()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                await LoadProductsAsync();
                return;
            }

            var results = await _productService.SearchProductsAsync(SearchText);
            AvailableProducts = new ObservableCollection<Product>(results.Where(p => p.Stock > 0));
        }
        catch (Exception ex)
        {
            NotificationService.ShowError("Error", $"Search error: {ex.Message}");
        }
    }

    /// <summary>
    /// Add selected product to cart.
    /// </summary>
    [RelayCommand]
    public void AddToCart()
    {
        if (SelectedProduct == null || SelectedQuantity <= 0)
        {
            NotificationService.ShowWarning("Warning", "Please select a product and quantity.");
            return;
        }

        if (SelectedProduct.Stock < SelectedQuantity)
        {
            NotificationService.ShowWarning("Warning", $"Not enough stock. Available: {SelectedProduct.Stock}");
            return;
        }

        // Check if product already in cart
        var existingItem = CartItems.FirstOrDefault(c => c.ProductId == SelectedProduct.Id);
        if (existingItem != null)
        {
            if (SelectedProduct.Stock >= (existingItem.Quantity + SelectedQuantity))
            {
                existingItem.Quantity += SelectedQuantity;
                existingItem.Subtotal = existingItem.UnitPrice * existingItem.Quantity;
            }
            else
            {
                NotificationService.ShowWarning("Warning", "Not enough stock for this quantity.");
            }
        }
        else
        {
            CartItems.Add(new CartItem
            {
                ProductId = SelectedProduct.Id,
                ProductName = SelectedProduct.Name,
                UnitPrice = SelectedProduct.Price,
                Quantity = SelectedQuantity,
                Subtotal = SelectedProduct.Price * SelectedQuantity
            });
        }

        SelectedQuantity = 1;
        CalculateTotals();
    }

    /// <summary>
    /// Remove item from cart.
    /// </summary>
    [RelayCommand]
    public void RemoveFromCart(CartItem? item)
    {
        if (item == null)
            return;

        CartItems.Remove(item);
        CalculateTotals();
    }

    /// <summary>
    /// Update item quantity in cart.
    /// </summary>
    [RelayCommand]
    public void UpdateQuantity(CartItem? item)
    {
        if (item == null || item.Quantity <= 0)
            return;

        var product = AvailableProducts.FirstOrDefault(p => p.Id == item.ProductId);
        if (product != null && product.Stock < item.Quantity)
        {
            item.Quantity = product.Stock;
            NotificationService.ShowWarning("Warning", $"Stock limit reached. Max: {product.Stock}");
        }

        item.Subtotal = item.UnitPrice * item.Quantity;
        CalculateTotals();
    }

    /// <summary>
    /// Clear all items from cart.
    /// </summary>
    [RelayCommand]
    public void ClearCart()
    {
        var result = NotificationService.ShowConfirm(
            "Confirm", "Clear the entire cart?"
        );

        if (result)
        {
            CartItems.Clear();
            CalculateTotals();
        }
    }

    /// <summary>
    /// Apply discount by percentage.
    /// </summary>
    [RelayCommand]
    public void ApplyDiscount()
    {
        if (DiscountPercent < 0 || DiscountPercent > 100)
        {
            NotificationService.ShowWarning("Warning", "Discount must be between 0 and 100%");
            return;
        }

        DiscountAmount = Subtotal * (DiscountPercent / 100);
        CalculateTotals();
    }

    /// <summary>
    /// Open payment dialog.
    /// </summary>
    [RelayCommand]
    public void ProcessPayment()
    {
        if (CartItems.Count == 0)
        {
            NotificationService.ShowWarning("Warning", "Cart is empty.");
            return;
        }

        AmountReceived = 0;
        Change = 0;
        ShowPaymentDialog = true;
    }

    /// <summary>
    /// Complete the payment and create order.
    /// </summary>
    [RelayCommand]
    public async Task CompletePaymentAsync()
    {
        if (AmountReceived < FinalAmount)
        {
            NotificationService.ShowWarning("Warning", "Amount received is less than total amount.");
            return;
        }

        try
        {
            IsProcessing = true;

            // Create order items list
            var items = CartItems.Select(c => (c.ProductId, c.Quantity)).ToList();

            var (success, message, order) = await _orderService.CreateOrderAsync(
                customerId: SessionManager.CurrentUserId,
                items: items,
                discount: DiscountAmount
            );

            if (success && order != null)
            {
                // Update order status to Completed
                await _orderService.UpdateOrderStatusAsync(order.Id, "Completed");
                await _pdfService.GenerateReceiptAsync(order.Id);

                Change = AmountReceived - FinalAmount;
                LastOrder = order;
                OrderCompleted = true;

                NotificationService.ShowSuccess("Success", $"Order created successfully! Bill #: {order.Id}");

                // Reset for next order
                CartItems.Clear();
                DiscountAmount = 0;
                DiscountPercent = 0;
                AmountReceived = 0;
                Change = 0;
                CalculateTotals();
            }
            else
            {
                NotificationService.ShowError("Error", message);
            }

            ShowPaymentDialog = false;
        }
        catch (Exception ex)
        {
            NotificationService.ShowError("Error", $"Payment failed: {ex.Message}");
        }
        finally
        {
            IsProcessing = false;
        }
    }

    /// <summary>
    /// Cancel payment dialog.
    /// </summary>
    [RelayCommand]
    public void CancelPayment()
    {
        ShowPaymentDialog = false;
        AmountReceived = 0;
        Change = 0;
    }

    /// <summary>
    /// Print receipt for the last order.
    /// </summary>
    [RelayCommand]
    public void PrintReceipt()
    {
        if (LastOrder == null)
        {
            NotificationService.ShowWarning("Warning", "No order to print.");
            return;
        }

        // TODO: Implement receipt printing (Phase 7)
        NotificationService.ShowInfo("Info", "Receipt printing will be implemented in Phase 7 (PDF Generation)");
    }

    /// <summary>
    /// Calculate order totals.
    /// </summary>
    private void CalculateTotals()
    {
        Subtotal = CartItems.Sum(c => c.Subtotal);
        FinalAmount = Subtotal - DiscountAmount;
    }
}

/// <summary>
/// Represents a product item in the shopping cart.
/// </summary>
public class CartItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal Subtotal { get; set; }
}
