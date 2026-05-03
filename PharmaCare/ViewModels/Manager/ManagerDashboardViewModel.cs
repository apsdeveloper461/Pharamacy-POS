using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PharmaCare.Helpers;
using PharmaCare.Models;
using PharmaCare.Services;
using System.Collections.ObjectModel;

namespace PharmaCare.ViewModels.Manager;

/// <summary>
/// ViewModel for the manager dashboard.
/// Provides sales, stock, and expiry overview.
/// </summary>
public partial class ManagerDashboardViewModel : BaseViewModel
{
    private readonly ProductService _productService;
    private readonly OrderService _orderService;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private decimal totalRevenue;

    [ObservableProperty]
    private int totalOrders;

    [ObservableProperty]
    private decimal averageOrderValue;

    [ObservableProperty]
    private int totalProducts;

    [ObservableProperty]
    private int lowStockCount;

    [ObservableProperty]
    private int expiringCount;

    [ObservableProperty]
    private string lastUpdated = "Not loaded yet";

    [ObservableProperty]
    private ObservableCollection<Product> lowStockProducts = new();

    [ObservableProperty]
    private ObservableCollection<Product> expiringProducts = new();

    public ManagerDashboardViewModel()
    {
        _productService = new ProductService();
        _orderService = new OrderService();
        _ = LoadDashboardAsync();
    }

    [RelayCommand]
    public async Task LoadDashboardAsync()
    {
        try
        {
            IsLoading = true;

            var products = await _productService.GetAllProductsAsync();
            var lowStock = await _productService.GetLowStockProductsAsync(10);
            var expiring = await _productService.GetExpiringProductsAsync(30);
            var summary = await _orderService.GetSalesSummaryAsync();

            TotalProducts = products.Count;
            LowStockProducts = new ObservableCollection<Product>(lowStock);
            ExpiringProducts = new ObservableCollection<Product>(expiring);
            LowStockCount = LowStockProducts.Count;
            ExpiringCount = ExpiringProducts.Count;
            TotalRevenue = summary.TotalRevenue;
            TotalOrders = summary.TotalOrders;
            AverageOrderValue = summary.AverageOrderValue;
            LastUpdated = DateTime.Now.ToString("MMM dd, yyyy hh:mm tt");
        }
        catch (Exception ex)
        {
            NotificationService.ShowError("Dashboard Error", $"Unable to load manager dashboard: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }
}
