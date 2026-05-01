using EAD_Smester_Project.Core;
using EAD_Smester_Project.Models;
using EAD_Smester_Project.Services;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Collections.Specialized;
using System.Windows.Input;

namespace EAD_Smester_Project.ViewModels;

public sealed class BulkImportViewModel : ObservableObject
{
    private readonly IProductService _productService;
    private readonly Action _backAction;

    private string _csvFilePath = string.Empty;
    private string _statusMessage = string.Empty;
    private int _importedCount;

    public BulkImportViewModel(IProductService productService, Action backAction)
    {
        _productService = productService;
        _backAction = backAction;

        PreviewRows = new ObservableCollection<BulkImportPreviewRowViewModel>();
        PreviewRows.CollectionChanged += PreviewRows_CollectionChanged;
        SampleProducts = new ObservableCollection<string>
        {
            "Name,Category,Barcode,UnitPrice,StockQuantity,ExpiryDate",
            "Aspirin 500mg,Pain Relief,BAR-001,50,100,2026-12-31",
            "Vitamin D,Supplements,BAR-002,150,75,2027-06-30",
            "Cough Syrup,Cold and Flu,BAR-003,200,50,2026-09-15"
        };

        BackCommand = new RelayCommand(Back);
        BrowseCommand = new RelayCommand(Browse);
        PreviewCommand = new RelayCommand(Preview);
        AddValidCommand = new RelayCommand(AddValidRows, () => PreviewRows.Count > 0);
        DownloadTemplateCommand = new RelayCommand(DownloadTemplate);
    }

    public ObservableCollection<BulkImportPreviewRowViewModel> PreviewRows { get; }
    public ObservableCollection<string> SampleProducts { get; }

    public string CsvFilePath
    {
        get => _csvFilePath;
        set => SetProperty(ref _csvFilePath, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public int ImportedCount
    {
        get => _importedCount;
        private set => SetProperty(ref _importedCount, value);
    }

    public ICommand BackCommand { get; }
    public ICommand BrowseCommand { get; }
    public ICommand PreviewCommand { get; }
    public ICommand AddValidCommand { get; }
    public ICommand DownloadTemplateCommand { get; }

    private void Browse()
    {
        var dialog = new OpenFileDialog
        {
            DefaultExt = ".csv",
            Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*"
        };

        if (dialog.ShowDialog() == true)
        {
            CsvFilePath = dialog.FileName;
        }
    }

    private void Preview()
    {
        if (string.IsNullOrWhiteSpace(CsvFilePath) || !File.Exists(CsvFilePath))
        {
            StatusMessage = "Please select a valid CSV file.";
            return;
        }

        try
        {
            PreviewRows.Clear();
            ImportedCount = 0;

            var lines = File.ReadAllLines(CsvFilePath);
            if (lines.Length < 2)
            {
                StatusMessage = "CSV file must contain header and at least one data row.";
                return;
            }

            for (int i = 1; i < lines.Length; i++)
            {
                var line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                var rowNumber = i + 1;
                var columns = line.Split(',');
                var row = new BulkImportPreviewRowViewModel(rowNumber, RemoveRowFromPreview);

                row.Name = columns.ElementAtOrDefault(0)?.Trim() ?? string.Empty;
                row.Category = columns.ElementAtOrDefault(1)?.Trim() ?? string.Empty;
                row.Barcode = columns.ElementAtOrDefault(2)?.Trim() ?? string.Empty;
                row.UnitPriceText = columns.ElementAtOrDefault(3)?.Trim() ?? string.Empty;
                row.StockQuantityText = columns.ElementAtOrDefault(4)?.Trim() ?? string.Empty;
                row.ExpiryDateText = columns.ElementAtOrDefault(5)?.Trim() ?? string.Empty;
                row.Validate();

                PreviewRows.Add(row);
            }

            StatusMessage = PreviewRows.Count == 0
                ? "No product rows were found in the CSV file."
                : $"Preview loaded. {PreviewRows.Count} row(s) ready for review.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Preview failed: {ex.Message}";
        }
    }

    private void AddValidRows()
    {
        if (PreviewRows.Count == 0)
        {
            StatusMessage = "There are no preview rows to add.";
            return;
        }

        var importedThisRun = 0;
        var erroredRows = 0;
        var rowsToRemove = new List<BulkImportPreviewRowViewModel>();

        foreach (var row in PreviewRows.ToList())
        {
            if (!row.TryCreateProduct(out var product, out var errorMessage))
            {
                row.StatusMessage = errorMessage;
                erroredRows++;
                continue;
            }

            try
            {
                UpsertProduct(product);
                row.MarkImported();
                rowsToRemove.Add(row);
                importedThisRun++;
            }
            catch (Exception ex)
            {
                row.StatusMessage = ex.Message;
                erroredRows++;
            }
        }

        foreach (var row in rowsToRemove)
        {
            PreviewRows.Remove(row);
        }

        ImportedCount += importedThisRun;
        StatusMessage = importedThisRun > 0
            ? $"Imported {importedThisRun} product(s). {PreviewRows.Count} row(s) remain in preview."
            : $"No valid rows were added. {erroredRows} row(s) need attention.";

        (AddValidCommand as RelayCommand)?.RaiseCanExecuteChanged();
    }

    private void UpsertProduct(Product product)
    {
        var existingProduct = _productService.GetProducts()
            .FirstOrDefault(p => p.Barcode == product.Barcode);

        if (existingProduct is null)
        {
            _productService.AddProduct(product);
            return;
        }

        product.Id = existingProduct.Id;
        _productService.UpdateProduct(product);
    }

    private void RemoveRowFromPreview(BulkImportPreviewRowViewModel row)
    {
        PreviewRows.Remove(row);
        (AddValidCommand as RelayCommand)?.RaiseCanExecuteChanged();
        StatusMessage = PreviewRows.Count == 0 ? "Preview cleared." : StatusMessage;
    }

    private void PreviewRows_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        (AddValidCommand as RelayCommand)?.RaiseCanExecuteChanged();
    }

    private void DownloadTemplate()
    {
        try
        {
            var templatePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "PharmacyPOS_ProductTemplate.csv");

            var lines = new[]
            {
                "Name,Category,Barcode,UnitPrice,StockQuantity,ExpiryDate",
                "Paracetamol 500mg,Pain Relief,MED-0001,80,50,2027-06-30",
                "Amoxicillin 250mg,Antibiotic,MED-0002,240,40,2026-12-31",
                "Vitamin C,Supplements,MED-0003,150,75,2028-03-31"
            };

            File.WriteAllLines(templatePath, lines);
            StatusMessage = $"Template downloaded to: {templatePath}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Download failed: {ex.Message}";
        }
    }

    private void Back()
    {
        _backAction();
    }
}
