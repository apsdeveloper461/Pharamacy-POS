using EAD_Smester_Project.Core;
using EAD_Smester_Project.Models;
using EAD_Smester_Project.Services;
using QRCoder;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace EAD_Smester_Project.ViewModels;

public sealed class ProductManagementViewModel : ObservableObject
{
    private readonly IProductService _productService;
    private readonly Action _backAction;
    private readonly Action _bulkImportAction;

    private Product? _selectedProduct;
    private string _searchTerm = string.Empty;
    private string _name = string.Empty;
    private string _category = string.Empty;
    private string _barcode = string.Empty;
    private decimal _unitPrice;
    private int _stockQuantity;
    private DateTime? _expiryDate;
    private string _statusMessage = string.Empty;
    private bool _isStatusError;
    private string _backendErrorMessage = string.Empty;
    private string _nameError = string.Empty;
    private string _categoryError = string.Empty;
    private string _barcodeError = string.Empty;
    private string _unitPriceError = string.Empty;
    private string _stockQuantityError = string.Empty;
    private string _expiryDateError = string.Empty;
    private ImageSource? _qrCodeImage;
    private string _productShareText = string.Empty;

    public ProductManagementViewModel(IProductService productService, Action backAction, Action bulkImportAction)
    {
        _productService = productService;
        _backAction = backAction;
        _bulkImportAction = bulkImportAction;

        Products = new ObservableCollection<Product>();

        BackCommand = new RelayCommand(Back);
        SearchCommand = new RelayCommand(Search);
        SaveCommand = new RelayCommand(Save);
        DeleteCommand = new RelayCommand(Delete, () => SelectedProduct is not null);
        NewCommand = new RelayCommand(() => ClearForm());
        BulkImportCommand = new RelayCommand(OpenBulkImport);
        CopyShareCommand = new RelayCommand(CopyShareText, () => !string.IsNullOrWhiteSpace(ProductShareText));
        SaveQrCodeCommand = new RelayCommand(SaveQrCodeImage, () => !string.IsNullOrWhiteSpace(ProductShareText));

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
                else
                {
                    UpdateQrCodePreview();
                }

                OnPropertyChanged(nameof(SaveButtonText));

                (DeleteCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (CopyShareCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (SaveQrCodeCommand as RelayCommand)?.RaiseCanExecuteChanged();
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
        set
        {
            if (SetProperty(ref _name, value))
            {
                UpdateQrCodePreview();
            }
        }
    }

    public string Category
    {
        get => _category;
        set
        {
            if (SetProperty(ref _category, value))
            {
                UpdateQrCodePreview();
            }
        }
    }

    public string Barcode
    {
        get => _barcode;
        set
        {
            if (SetProperty(ref _barcode, value))
            {
                UpdateQrCodePreview();
            }
        }
    }

    public decimal UnitPrice
    {
        get => _unitPrice;
        set
        {
            if (SetProperty(ref _unitPrice, value))
            {
                UpdateQrCodePreview();
            }
        }
    }

    public int StockQuantity
    {
        get => _stockQuantity;
        set
        {
            if (SetProperty(ref _stockQuantity, value))
            {
                UpdateQrCodePreview();
            }
        }
    }

    public DateTime? ExpiryDate
    {
        get => _expiryDate;
        set
        {
            if (SetProperty(ref _expiryDate, value))
            {
                UpdateQrCodePreview();
            }
        }
    }

    public ImageSource? QrCodeImage
    {
        get => _qrCodeImage;
        private set => SetProperty(ref _qrCodeImage, value);
    }

    public string ProductShareText
    {
        get => _productShareText;
        private set
        {
            if (SetProperty(ref _productShareText, value))
            {
                (CopyShareCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (SaveQrCodeCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public bool IsStatusError
    {
        get => _isStatusError;
        private set => SetProperty(ref _isStatusError, value);
    }

    public string BackendErrorMessage
    {
        get => _backendErrorMessage;
        private set
        {
            if (SetProperty(ref _backendErrorMessage, value))
            {
                OnPropertyChanged(nameof(HasBackendError));
            }
        }
    }

    public bool HasBackendError => !string.IsNullOrWhiteSpace(BackendErrorMessage);

    public string NameError
    {
        get => _nameError;
        private set => SetProperty(ref _nameError, value);
    }

    public string CategoryError
    {
        get => _categoryError;
        private set => SetProperty(ref _categoryError, value);
    }

    public string BarcodeError
    {
        get => _barcodeError;
        private set => SetProperty(ref _barcodeError, value);
    }

    public string UnitPriceError
    {
        get => _unitPriceError;
        private set => SetProperty(ref _unitPriceError, value);
    }

    public string StockQuantityError
    {
        get => _stockQuantityError;
        private set => SetProperty(ref _stockQuantityError, value);
    }

    public string ExpiryDateError
    {
        get => _expiryDateError;
        private set => SetProperty(ref _expiryDateError, value);
    }

    public ICommand BackCommand { get; }
    public ICommand SearchCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand NewCommand { get; }
    public ICommand BulkImportCommand { get; }
    public ICommand CopyShareCommand { get; }
    public ICommand SaveQrCodeCommand { get; }

    public string SaveButtonText => SelectedProduct is null ? "Add Product" : "Update Product";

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
        if (!ValidateInputFields())
        {
            IsStatusError = true;
            ClearBackendError();
            StatusMessage = "Please fix highlighted validation errors.";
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
            Product savedProduct;

            if (SelectedProduct is null)
            {
                savedProduct = _productService.AddProduct(payload);
                LoadProducts(SearchTerm);
                ClearForm(clearStatus: true);
                StatusMessage = "Product added successfully.";
            }
            else
            {
                savedProduct = _productService.UpdateProduct(payload);
                LoadProducts(SearchTerm);
                ClearForm(clearStatus: true);
                StatusMessage = "Product updated successfully.";
            }

            IsStatusError = false;
            ClearBackendError();

            try
            {
                SaveQrCodeToDisk(savedProduct);
            }
            catch
            {
                // QR saving should not block product save.
            }

            return true;
        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("Barcode already exists", StringComparison.OrdinalIgnoreCase))
            {
                BarcodeError = "Barcode already exists.";
            }

            SetBackendError(ex.Message);
            IsStatusError = true;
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
            ClearForm(clearStatus: true);
            StatusMessage = "Product deleted successfully.";
            IsStatusError = false;
            ClearBackendError();
        }
        catch (Exception ex)
        {
            SetBackendError(ex.Message);
            IsStatusError = true;
            StatusMessage = ex.Message;
        }
    }

    private void ClearForm(bool clearStatus = true)
    {
        SelectedProduct = null;
        Name = string.Empty;
        Category = string.Empty;
        Barcode = string.Empty;
        UnitPrice = 0;
        StockQuantity = 0;
        ExpiryDate = null;
        QrCodeImage = null;
        ProductShareText = string.Empty;
        ClearFieldErrors();
        if (clearStatus)
        {
            StatusMessage = string.Empty;
            IsStatusError = false;
            ClearBackendError();
        }

        OnPropertyChanged(nameof(SaveButtonText));
    }

    private void Back()
    {
        if (!TrySavePendingChanges())
        {
            return;
        }

        _backAction();
    }

    private void OpenBulkImport()
    {
        if (!TrySavePendingChanges())
        {
            return;
        }

        _bulkImportAction();
    }

    private void CopyShareText()
    {
        if (string.IsNullOrWhiteSpace(ProductShareText))
        {
            return;
        }

        Clipboard.SetText(ProductShareText);
        IsStatusError = false;
        StatusMessage = "Product details copied to clipboard.";
    }

    private void SaveQrCodeImage()
    {
        if (SelectedProduct is null || string.IsNullOrWhiteSpace(ProductShareText))
        {
            return;
        }

        SaveQrCodeToDisk(SelectedProduct, true);
    }

    private void UpdateQrCodePreview()
    {
        if (SelectedProduct is null)
        {
            QrCodeImage = null;
            ProductShareText = string.Empty;
            return;
        }

        var shareText = BuildShareText(SelectedProduct.Id);
        ProductShareText = shareText;
        QrCodeImage = CreateQrImage(shareText);
    }

    private string BuildShareText(int productId)
    {
        var builder = new StringBuilder();
        builder.AppendLine("Pharmacy POS Product");
        builder.AppendLine($"Product ID: {productId}");
        builder.AppendLine($"Name: {Name}");
        builder.AppendLine($"Category: {Category}");
        builder.AppendLine($"Barcode: {Barcode}");
        builder.AppendLine($"Unit Price: {UnitPrice:C}");
        builder.AppendLine($"Stock Quantity: {StockQuantity}");
        builder.AppendLine($"Expiry Date: {(ExpiryDate.HasValue ? ExpiryDate.Value.ToString("yyyy-MM-dd") : "N/A")}");
        return builder.ToString();
    }

    private static ImageSource CreateQrImage(string payload)
    {
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
        var qrCode = new PngByteQRCode(data);
        var pngBytes = qrCode.GetGraphic(20);

        using var stream = new MemoryStream(pngBytes);
        var bitmap = new BitmapImage();
        bitmap.BeginInit();
        bitmap.CacheOption = BitmapCacheOption.OnLoad;
        bitmap.StreamSource = stream;
        bitmap.EndInit();
        bitmap.Freeze();
        return bitmap;
    }

    private void SaveQrCodeToDisk(Product product, bool userInitiated = false)
    {
        if (string.IsNullOrWhiteSpace(ProductShareText))
        {
            return;
        }

        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(ProductShareText, QRCodeGenerator.ECCLevel.Q);
        var qrCode = new PngByteQRCode(data);
        var pngBytes = qrCode.GetGraphic(20);

        var folderPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "PharmacyPOS", "ProductQR");

        Directory.CreateDirectory(folderPath);

        var filePath = Path.Combine(folderPath, $"Product-{product.Id:D6}.png");
        File.WriteAllBytes(filePath, pngBytes);

        if (userInitiated)
        {
            IsStatusError = false;
            StatusMessage = $"QR code saved to {filePath}";
        }
    }

    private bool ValidateInputFields()
    {
        ClearFieldErrors();
        var isValid = true;

        if (string.IsNullOrWhiteSpace(Name))
        {
            NameError = "Product name is required.";
            isValid = false;
        }

        if (string.IsNullOrWhiteSpace(Category))
        {
            CategoryError = "Category is required.";
            isValid = false;
        }

        if (string.IsNullOrWhiteSpace(Barcode))
        {
            BarcodeError = "Barcode is required.";
            isValid = false;
        }
        else
        {
            var normalizedBarcode = NormalizeBarcode(Barcode);
            var selectedProductId = SelectedProduct?.Id;
            var duplicateBarcodeExists = _productService
                .GetProducts()
                .Any(p => NormalizeBarcode(p.Barcode) == normalizedBarcode && p.Id != selectedProductId);

            if (duplicateBarcodeExists)
            {
                BarcodeError = "Barcode already exists.";
                isValid = false;
            }
        }

        if (UnitPrice < 0)
        {
            UnitPriceError = "Unit price cannot be negative.";
            isValid = false;
        }

        if (StockQuantity < 0)
        {
            StockQuantityError = "Stock quantity cannot be negative.";
            isValid = false;
        }

        if (ExpiryDate.HasValue && ExpiryDate.Value.Date < DateTime.Today)
        {
            ExpiryDateError = "Expiry date cannot be in the past.";
            isValid = false;
        }

        return isValid;
    }

    private void ClearFieldErrors()
    {
        NameError = string.Empty;
        CategoryError = string.Empty;
        BarcodeError = string.Empty;
        UnitPriceError = string.Empty;
        StockQuantityError = string.Empty;
        ExpiryDateError = string.Empty;
    }

    private void SetBackendError(string message)
    {
        BackendErrorMessage = message;
    }

    private void ClearBackendError()
    {
        BackendErrorMessage = string.Empty;
    }

    private static string NormalizeBarcode(string? barcode)
    {
        return (barcode ?? string.Empty).Trim().ToUpperInvariant();
    }
}
