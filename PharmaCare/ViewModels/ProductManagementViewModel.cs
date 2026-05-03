using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PharmaCare.Helpers;
using PharmaCare.Models;
using PharmaCare.Services;
using System.Collections.ObjectModel;

namespace PharmaCare.ViewModels;

/// <summary>
/// ViewModel for product management (Admin only).
/// Handles product list display, add/edit/delete operations, search, and QR code display.
/// </summary>
public partial class ProductManagementViewModel : BaseViewModel
{
    private readonly ProductService _productService;

    [ObservableProperty]
    private ObservableCollection<Product> products = new();

    [ObservableProperty]
    private Product? selectedProduct = null;

    [ObservableProperty]
    private bool isAddFormVisible = false;

    [ObservableProperty]
    private string? selectedQRCode = null;

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private string formName = string.Empty;

    [ObservableProperty]
    private string formCategory = string.Empty;

    [ObservableProperty]
    private string formManufacturer = string.Empty;

    [ObservableProperty]
    private string formBarcode = string.Empty;

    [ObservableProperty]
    private string formPriceText = string.Empty;

    [ObservableProperty]
    private string formQuantityText = string.Empty;

    [ObservableProperty]
    private DateTime formExpiryDate = DateTime.Now.AddYears(1);

    [ObservableProperty]
    private bool isLoading = false;

    [ObservableProperty]
    private string? successMessage = null;

    // Helper properties
    public bool IsFormValid =>
        !string.IsNullOrWhiteSpace(FormName) &&
        !string.IsNullOrWhiteSpace(FormBarcode) &&
        decimal.TryParse(FormPriceText, out var price) && price > 0 &&
        int.TryParse(FormQuantityText, out var qty) && qty >= 0 &&
        !HasErrors;

    public ProductManagementViewModel()
    {
        _productService = new ProductService();
        _ = LoadProductsAsync();
    }

    /// <summary>
    /// Load all products from database.
    /// </summary>
    [RelayCommand]
    public async Task LoadProductsAsync()
    {
        try
        {
            IsLoading = true;
            var products = await _productService.GetAllProductsAsync();
            Products = new ObservableCollection<Product>(products);
        }
        catch (Exception ex)
        {
            NotificationService.ShowError("Error", $"Error loading products: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// Search products by name, category, or barcode.
    /// </summary>
    [RelayCommand]
    public async Task SearchAsync()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                await LoadProductsAsync();
                return;
            }

            IsLoading = true;
            var results = await _productService.SearchProductsAsync(SearchText);
            Products = new ObservableCollection<Product>(results);
        }
        catch (Exception ex)
        {
            NotificationService.ShowError("Error", $"Search error: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// Display QR code for selected product.
    /// </summary>
    [RelayCommand]
    public void ShowQRCode(Product? product)
    {
        if (product == null || string.IsNullOrEmpty(product.QRCodePath))
        {
            NotificationService.ShowWarning("Warning", "QR code not available for this product.");
            return;
        }

        SelectedQRCode = product.QRCodePath;
    }

    /// <summary>
    /// Open add product form.
    /// </summary>
    [RelayCommand]
    public void OpenAddForm()
    {
        ClearForm();
        IsAddFormVisible = true;
        SelectedProduct = null;
    }

    /// <summary>
    /// Open edit product form.
    /// </summary>
    [RelayCommand]
    public void OpenEditForm(Product? product)
    {
        if (product == null)
            return;

        SelectedProduct = product;
        FormName = product.Name;
        FormCategory = product.Category;
        FormManufacturer = product.Manufacturer;
        FormBarcode = product.Barcode;
        FormPriceText = product.Price.ToString();
        FormQuantityText = product.Stock.ToString();
        FormExpiryDate = product.ExpiryDate;
        IsAddFormVisible = true;

        ClearAllErrors();
    }

    /// <summary>
    /// Save product (add or update).
    /// </summary>
    [RelayCommand]
    public async Task SaveProductAsync()
    {
        // Validate fields
        ClearAllErrors();
        bool hasError = false;

        if (string.IsNullOrWhiteSpace(FormName))
        {
            AddError(nameof(FormName), "Product name is required.");
            hasError = true;
        }

        if (string.IsNullOrWhiteSpace(FormBarcode))
        {
            AddError(nameof(FormBarcode), "Barcode is required.");
            hasError = true;
        }

        if (!decimal.TryParse(FormPriceText, out var price) || price <= 0)
        {
            AddError(nameof(FormPriceText), "Enter a valid price greater than 0.");
            hasError = true;
        }

        if (!int.TryParse(FormQuantityText, out var quantity) || quantity < 0)
        {
            AddError(nameof(FormQuantityText), "Enter a valid quantity.");
            hasError = true;
        }

        if (FormExpiryDate <= DateTime.Now)
        {
            AddError(nameof(FormExpiryDate), "Expiry date must be in the future.");
            hasError = true;
        }

        if (hasError)
            return;

        try
        {
            IsLoading = true;

            if (SelectedProduct == null)
            {
                // Add new product
                var (success, message, _) = await _productService.AddProductAsync(
                    FormName, FormCategory, FormManufacturer, FormBarcode,
                    price, quantity, FormExpiryDate
                );

                if (success)
                {
                    NotificationService.ShowSuccess("Success", message);
                    IsAddFormVisible = false;
                    ClearForm();
                    await LoadProductsAsync();
                }
                else
                {
                    NotificationService.ShowError("Error", message);
                }
            }
            else
            {
                // Update existing product
                var (success, message) = await _productService.UpdateProductAsync(
                    SelectedProduct.Id, FormName, FormCategory, FormManufacturer,
                    FormBarcode, price, quantity, FormExpiryDate
                );

                if (success)
                {
                    NotificationService.ShowSuccess("Success", message);
                    IsAddFormVisible = false;
                    ClearForm();
                    await LoadProductsAsync();
                }
                else
                {
                    NotificationService.ShowError("Error", message);
                }
            }
        }
        catch (Exception ex)
        {
            NotificationService.ShowError("Error", $"Error saving product: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// Delete product (soft delete).
    /// </summary>
    [RelayCommand]
    public async Task DeleteProductAsync(Product? product)
    {
        if (product == null)
            return;

        var result = NotificationService.ShowConfirm(
            "Confirm", $"Are you sure you want to delete '{product.Name}'?"
        );

        if (!result)
            return;

        try
        {
            IsLoading = true;
            var (success, message) = await _productService.DeleteProductAsync(product.Id);

            if (success)
            {
                NotificationService.ShowSuccess("Success", message);
                await LoadProductsAsync();
            }
            else
            {
                NotificationService.ShowError("Error", message);
            }
        }
        catch (Exception ex)
        {
            NotificationService.ShowError("Error", $"Error deleting product: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// Close add/edit form.
    /// </summary>
    [RelayCommand]
    public void CloseForm()
    {
        IsAddFormVisible = false;
        ClearForm();
        SelectedProduct = null;
    }

    /// <summary>
    /// Clear form fields.
    /// </summary>
    private void ClearForm()
    {
        FormName = string.Empty;
        FormCategory = string.Empty;
        FormManufacturer = string.Empty;
        FormBarcode = string.Empty;
        FormPriceText = string.Empty;
        FormQuantityText = string.Empty;
        FormExpiryDate = DateTime.Now.AddYears(1);
        ClearFormErrors();
    }

    private void ClearFormErrors()
    {
        ClearErrors(nameof(FormName));
        ClearErrors(nameof(FormBarcode));
        ClearErrors(nameof(FormPriceText));
        ClearErrors(nameof(FormQuantityText));
        ClearErrors(nameof(FormExpiryDate));
    }
}
