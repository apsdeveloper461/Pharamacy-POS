using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PharmaCare.Helpers;
using PharmaCare.Models;
using PharmaCare.Services;
using System.Collections.ObjectModel;

namespace PharmaCare.ViewModels.Manager;

/// <summary>
/// ViewModel for the manager inventory screen.
/// Provides searchable stock overview with alerts.
/// </summary>
public partial class ManagerInventoryViewModel : BaseViewModel
{
    private readonly ProductService _productService;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private ObservableCollection<Product> products = new();

    [ObservableProperty]
    private ObservableCollection<Product> lowStockProducts = new();

    [ObservableProperty]
    private ObservableCollection<Product> expiringProducts = new();

    [ObservableProperty]
    private int totalProducts;

    [ObservableProperty]
    private int lowStockCount;

    [ObservableProperty]
    private int expiringCount;

    [ObservableProperty]
    private string lastUpdated = "Not loaded yet";

    public ManagerInventoryViewModel()
    {
        _productService = new ProductService();
        _ = LoadInventoryAsync();
    }

    [RelayCommand]
    public async Task LoadInventoryAsync()
    {
        try
        {
            IsLoading = true;

            var allProducts = await _productService.GetAllProductsAsync();
            var filtered = string.IsNullOrWhiteSpace(SearchText)
                ? allProducts
                : allProducts.Where(p =>
                    p.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    p.Category.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    p.Manufacturer.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    p.Barcode.Contains(SearchText, StringComparison.OrdinalIgnoreCase)).ToList();

            var lowStock = await _productService.GetLowStockProductsAsync(10);
            var expiring = await _productService.GetExpiringProductsAsync(30);

            Products = new ObservableCollection<Product>(filtered.OrderBy(p => p.Name));
            LowStockProducts = new ObservableCollection<Product>(lowStock);
            ExpiringProducts = new ObservableCollection<Product>(expiring);
            TotalProducts = allProducts.Count;
            LowStockCount = LowStockProducts.Count;
            ExpiringCount = ExpiringProducts.Count;
            LastUpdated = DateTime.Now.ToString("MMM dd, yyyy hh:mm tt");
        }
        catch (Exception ex)
        {
            NotificationService.ShowError("Inventory Error", $"Unable to load inventory: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public async Task SearchInventoryAsync()
    {
        await LoadInventoryAsync();
    }

    [RelayCommand]
    public async Task RefreshAsync()
    {
        SearchText = string.Empty;
        await LoadInventoryAsync();
    }
}
