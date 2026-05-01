using EAD_Smester_Project.Core;
using EAD_Smester_Project.Models;
using System.Globalization;
using System.Windows.Input;

namespace EAD_Smester_Project.ViewModels;

public sealed class BulkImportPreviewRowViewModel : ObservableObject
{
    private readonly Action<BulkImportPreviewRowViewModel> _removeAction;
    private string _name = string.Empty;
    private string _category = string.Empty;
    private string _barcode = string.Empty;
    private string _unitPriceText = string.Empty;
    private string _stockQuantityText = string.Empty;
    private string _expiryDateText = string.Empty;
    private string _statusMessage = string.Empty;
    private bool _isImported;

    public BulkImportPreviewRowViewModel(int rowNumber, Action<BulkImportPreviewRowViewModel> removeAction)
    {
        RowNumber = rowNumber;
        _removeAction = removeAction;
        RemoveCommand = new RelayCommand(() => _removeAction(this));
    }

    public int RowNumber { get; }

    public string Name
    {
        get => _name;
        set
        {
            if (SetProperty(ref _name, value))
            {
                Validate();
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
                Validate();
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
                Validate();
            }
        }
    }

    public string UnitPriceText
    {
        get => _unitPriceText;
        set
        {
            if (SetProperty(ref _unitPriceText, value))
            {
                Validate();
            }
        }
    }

    public string StockQuantityText
    {
        get => _stockQuantityText;
        set
        {
            if (SetProperty(ref _stockQuantityText, value))
            {
                Validate();
            }
        }
    }

    public string ExpiryDateText
    {
        get => _expiryDateText;
        set
        {
            if (SetProperty(ref _expiryDateText, value))
            {
                Validate();
            }
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public bool IsImported
    {
        get => _isImported;
        private set => SetProperty(ref _isImported, value);
    }

    public bool IsValid => string.Equals(StatusMessage, "Ready to add.", StringComparison.OrdinalIgnoreCase);

    public ICommand RemoveCommand { get; }

    public void MarkImported()
    {
        IsImported = true;
        StatusMessage = "Imported.";
    }

    public void Validate()
    {
        if (IsImported)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(Name))
        {
            StatusMessage = "Name is required.";
            return;
        }

        if (string.IsNullOrWhiteSpace(Category))
        {
            StatusMessage = "Category is required.";
            return;
        }

        if (string.IsNullOrWhiteSpace(Barcode))
        {
            StatusMessage = "Barcode is required.";
            return;
        }

        if (!decimal.TryParse(UnitPriceText, NumberStyles.Any, CultureInfo.InvariantCulture, out var unitPrice))
        {
            StatusMessage = "Unit price is invalid.";
            return;
        }

        if (unitPrice < 0)
        {
            StatusMessage = "Unit price cannot be negative.";
            return;
        }

        if (!int.TryParse(StockQuantityText, out var stockQuantity))
        {
            StatusMessage = "Stock quantity is invalid.";
            return;
        }

        if (stockQuantity < 0)
        {
            StatusMessage = "Stock quantity cannot be negative.";
            return;
        }

        if (!string.IsNullOrWhiteSpace(ExpiryDateText))
        {
            if (!DateTime.TryParse(ExpiryDateText, out var parsedExpiryDate))
            {
                StatusMessage = "Expiry date is invalid.";
                return;
            }

            if (parsedExpiryDate.Date < DateTime.Today)
            {
                StatusMessage = "Expiry date cannot be in the past.";
                return;
            }
        }

        StatusMessage = "Ready to add.";
    }

    public bool TryCreateProduct(out Product product, out string errorMessage)
    {
        product = new Product();
        errorMessage = string.Empty;

        Validate();
        if (!IsValid)
        {
            errorMessage = StatusMessage;
            return false;
        }

        product = new Product
        {
            Name = Name.Trim(),
            Category = Category.Trim(),
            Barcode = Barcode.Trim(),
            UnitPrice = decimal.Parse(UnitPriceText, NumberStyles.Any, CultureInfo.InvariantCulture),
            StockQuantity = int.Parse(StockQuantityText),
            ExpiryDate = string.IsNullOrWhiteSpace(ExpiryDateText) ? null : DateTime.Parse(ExpiryDateText)
        };

        return true;
    }
}
