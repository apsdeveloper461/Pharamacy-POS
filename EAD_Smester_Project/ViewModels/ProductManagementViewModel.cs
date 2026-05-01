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
        NewCommand = new RelayCommand(ClearForm);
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

    public ICommand BackCommand { get; }
    public ICommand SearchCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand NewCommand { get; }
    public ICommand BulkImportCommand { get; }
    public ICommand CopyShareCommand { get; }
    public ICommand SaveQrCodeCommand { get; }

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

        if (string.IsNullOrWhiteSpace(Category))
        {
            StatusMessage = "Product category is required.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(Barcode))
        {
            StatusMessage = "Barcode is required.";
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

        if (ExpiryDate.HasValue && ExpiryDate.Value.Date < DateTime.Today)
        {
            StatusMessage = "Expiry date cannot be in the past.";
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
                Products.Add(savedProduct);
                SelectedProduct = savedProduct;
            }
            else
            {
                var selected = SelectedProduct;
                savedProduct = _productService.UpdateProduct(payload);
                var selectedIndex = Products.IndexOf(selected);

                if (selectedIndex >= 0)
                {
                    Products[selectedIndex] = savedProduct;
                }

                SelectedProduct = savedProduct;
            }

            UpdateQrCodePreview();

            try
            {
                SaveQrCodeToDisk(savedProduct);
            }
            catch
            {
                // QR saving should not block product save.
            }

            StatusMessage = SelectedProduct?.Id == 0 ? "Product saved successfully." : "Product saved successfully.";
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
        QrCodeImage = null;
        ProductShareText = string.Empty;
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
            StatusMessage = $"QR code saved to {filePath}";
        }
    }
}
