using EAD_Smester_Project.Core;
using EAD_Smester_Project.Models;
using EAD_Smester_Project.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace EAD_Smester_Project.ViewModels;

public sealed class ProductManagementViewModel : ObservableObject
{
    private readonly IProductService _productService;
    private readonly Action _backAction;

    private Product? _selectedProduct;
    private string _searchTerm = string.Empty;
    private string _name = string.Empty;
    private string _category = string.Empty;
    private string _barcode = string.Empty;
    private decimal _unitPrice;
    private int _stockQuantity;
    private DateTime? _expiryDate;
    private string _statusMessage = string.Empty;

    public ProductManagementViewModel(IProductService productService, Action backAction)
    {
        _productService = productService;
        _backAction = backAction;

        Products = new ObservableCollection<Product>();

        BackCommand = new RelayCommand(Back);
        SearchCommand = new RelayCommand(Search);
        SaveCommand = new RelayCommand(Save);
        DeleteCommand = new RelayCommand(Delete, () => SelectedProduct is not null);
        NewCommand = new RelayCommand(ClearForm);

        LoadProducts();
    }

    public ObservableCollection<Product> Products { get; }

    public Product? SelectedProduct
    {
        get => _selectedProduct;
        set
        {
            if (SetProperty(ref _selectedProduct, value))
            {
                if (value is not null)
                {
                    Name = value.Name;
                    Category = value.Category;
                    Barcode = value.Barcode;
                    UnitPrice = value.UnitPrice;
                    StockQuantity = value.StockQuantity;
                    ExpiryDate = value.ExpiryDate;
                }

                (DeleteCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }
    }

    public string SearchTerm
    {
        get => _searchTerm;
        set => SetProperty(ref _searchTerm, value);
    }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string Category
    {
        get => _category;
        set => SetProperty(ref _category, value);
    }

    public string Barcode
    {
        get => _barcode;
        set => SetProperty(ref _barcode, value);
    }

    public decimal UnitPrice
    {
        get => _unitPrice;
        set => SetProperty(ref _unitPrice, value);
    }

    public int StockQuantity
    {
        get => _stockQuantity;
        set => SetProperty(ref _stockQuantity, value);
    }

    public DateTime? ExpiryDate
    {
        get => _expiryDate;
        set => SetProperty(ref _expiryDate, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public ICommand BackCommand { get; }
    public ICommand SearchCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand NewCommand { get; }

    public bool TrySavePendingChanges()
    {
        if (SelectedProduct is null)
        {
            return true;
        }

        return SaveCore();
    }

    private void LoadProducts(string? searchTerm = null)
    {
        Products.Clear();

        foreach (var product in _productService.GetProducts(searchTerm))
        {
            Products.Add(product);
        }
    }

    private void Search()
    {
        LoadProducts(SearchTerm);
    }

    private void Save()
    {
        SaveCore();
    }

    private bool SaveCore()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            StatusMessage = "Product name is required.";
            return false;
        }

        if (UnitPrice < 0)
        {
            StatusMessage = "Unit price cannot be negative.";
            return false;
        }

        if (StockQuantity < 0)
        {
            StatusMessage = "Stock quantity cannot be negative.";
            return false;
        }

        var payload = new Product
        {
            Id = SelectedProduct?.Id ?? 0,
            Name = Name,
            Category = Category,
            Barcode = Barcode,
            UnitPrice = UnitPrice,
            StockQuantity = StockQuantity,
            ExpiryDate = ExpiryDate
        };

        try
        {
            if (SelectedProduct is null)
            {
                var createdProduct = _productService.AddProduct(payload);
                Products.Add(createdProduct);
                SelectedProduct = createdProduct;
                StatusMessage = "Product added successfully.";
                return true;
            }

            var selected = SelectedProduct;
            var updatedProduct = _productService.UpdateProduct(payload);
            var selectedIndex = Products.IndexOf(selected);

            if (selectedIndex >= 0)
            {
                Products[selectedIndex] = updatedProduct;
            }

            SelectedProduct = updatedProduct;
            StatusMessage = "Product updated successfully.";
            return true;
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
            return false;
        }
    }

    private void Delete()
    {
        if (SelectedProduct is null)
        {
            return;
        }

        try
        {
            _productService.DeleteProduct(SelectedProduct.Id);
            Products.Remove(SelectedProduct);
            ClearForm();
            StatusMessage = "Product deleted successfully.";
        }
        catch (Exception ex)
        {
            StatusMessage = ex.Message;
        }
    }

    private void ClearForm()
    {
        SelectedProduct = null;
        Name = string.Empty;
        Category = string.Empty;
        Barcode = string.Empty;
        UnitPrice = 0;
        StockQuantity = 0;
        ExpiryDate = null;
        StatusMessage = string.Empty;
    }

    private void Back()
    {
        if (!TrySavePendingChanges())
        {
            return;
        }

        _backAction();
    }
}
