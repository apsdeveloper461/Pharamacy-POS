using EAD_Smester_Project.Core;
using EAD_Smester_Project.Models;
using EAD_Smester_Project.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.IO;

namespace EAD_Smester_Project.ViewModels;

public sealed class BulkImportViewModel : ObservableObject
{
    private readonly IBulkImportService _bulkImportService;
    private readonly Action _backAction;

    private string _csvFilePath = string.Empty;
    private string _statusMessage = string.Empty;
    private int _importedCount;

    public BulkImportViewModel(IBulkImportService bulkImportService, Action backAction)
    {
        _bulkImportService = bulkImportService;
        _backAction = backAction;

        SampleProducts = new ObservableCollection<string>
        {
            "Name,Category,Barcode,UnitPrice,StockQuantity,ExpiryDate",
            "Aspirin 500mg,Pain Relief,BAR-001,50,100,2026-12-31",
            "Vitamin D,Supplements,BAR-002,150,75,2027-06-30",
            "Cough Syrup,Cold and Flu,BAR-003,200,50,2026-09-15"
        };

        BackCommand = new RelayCommand(Back);
        BrowseCommand = new RelayCommand(Browse);
        ImportCommand = new RelayCommand(Import);
        DownloadTemplateCommand = new RelayCommand(DownloadTemplate);
    }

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
    public ICommand ImportCommand { get; }
    public ICommand DownloadTemplateCommand { get; }

    private void Browse()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            DefaultExt = ".csv",
            Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*"
        };

        if (dialog.ShowDialog() == true)
        {
            CsvFilePath = dialog.FileName;
        }
    }

    private void Import()
    {
        if (string.IsNullOrWhiteSpace(CsvFilePath) || !File.Exists(CsvFilePath))
        {
            StatusMessage = "Please select a valid CSV file.";
            return;
        }

        try
        {
            ImportedCount = _bulkImportService.ImportProductsFromCsv(CsvFilePath);
            StatusMessage = $"Successfully imported {ImportedCount} products.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Import failed: {ex.Message}";
        }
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
