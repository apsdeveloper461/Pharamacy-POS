using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PharmaCare.Helpers;
using PharmaCare.Services;
using System.Collections.ObjectModel;
using System.Windows;

namespace PharmaCare.ViewModels;

/// <summary>
/// ViewModel for CSV bulk product import (Admin only).
/// Handles file selection, validation, and import progress.
/// </summary>
public partial class CSVImportViewModel : BaseViewModel
{
    private readonly CSVService _csvService;

    [ObservableProperty]
    private string selectedFilePath = string.Empty;

    [ObservableProperty]
    private bool isImporting = false;

    [ObservableProperty]
    private int importProgress = 0;

    [ObservableProperty]
    private string importStatus = string.Empty;

    [ObservableProperty]
    private bool showResults = false;

    [ObservableProperty]
    private int importedCount = 0;

    [ObservableProperty]
    private int errorCount = 0;

    [ObservableProperty]
    private ObservableCollection<string> importErrors = new();

    [ObservableProperty]
    private string sampleCSVContent = string.Empty;

    public CSVImportViewModel()
    {
        _csvService = new CSVService();
        SampleCSVContent = CSVService.GenerateSampleCSV();
    }

    /// <summary>
    /// Browse for a CSV file.
    /// </summary>
    [RelayCommand]
    public void BrowseFile()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
            Title = "Select CSV file to import"
        };

        if (dialog.ShowDialog() == true)
        {
            SelectedFilePath = dialog.FileName;
        }
    }

    /// <summary>
    /// Start the CSV import process.
    /// </summary>
    [RelayCommand]
    public async Task ImportAsync()
    {
        if (string.IsNullOrWhiteSpace(SelectedFilePath))
        {
            NotificationService.ShowWarning("Warning", "Please select a CSV file first.");
            return;
        }

        if (!System.IO.File.Exists(SelectedFilePath))
        {
            NotificationService.ShowError("Error", "Selected file does not exist.");
            SelectedFilePath = string.Empty;
            return;
        }

        try
        {
            IsImporting = true;
            ImportProgress = 0;
            ImportStatus = "Importing...";
            ImportErrors.Clear();

            var (success, message, importedCount, errorCount) = 
                await _csvService.ImportProductsAsync(SelectedFilePath);

            ImportedCount = importedCount;
            ErrorCount = errorCount;

            if (success)
            {
                // Get errors from service
                var errors = _csvService.GetImportErrors();
                foreach (var error in errors)
                {
                    ImportErrors.Add(error);
                }

                ImportStatus = message;
                ImportProgress = 100;
                ShowResults = true;

                if (errorCount == 0)
                {
                    NotificationService.ShowSuccess("Success", $"All {importedCount} products imported successfully!");
                }
                else
                {
                    NotificationService.ShowInfo("Import Complete", message);
                }
            }
            else
            {
                NotificationService.ShowError("Error", message);
                ImportStatus = message;
            }
        }
        catch (Exception ex)
        {
            NotificationService.ShowError("Error", $"Import failed: {ex.Message}");
            ImportStatus = $"Error: {ex.Message}";
        }
        finally
        {
            IsImporting = false;
        }
    }

    /// <summary>
    /// Download the sample CSV template.
    /// </summary>
    [RelayCommand]
    public void DownloadTemplate()
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Filter = "CSV files (*.csv)|*.csv",
            FileName = "products_template.csv",
            Title = "Save CSV template"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                System.IO.File.WriteAllText(dialog.FileName, SampleCSVContent);
                NotificationService.ShowSuccess("Success", $"Template saved to {dialog.FileName}");
                SelectedFilePath = dialog.FileName;
            }
            catch (Exception ex)
            {
                NotificationService.ShowError("Error", $"Failed to save template: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Reset the form for a new import.
    /// </summary>
    [RelayCommand]
    public void ResetForm()
    {
        SelectedFilePath = string.Empty;
        ImportProgress = 0;
        ImportStatus = string.Empty;
        ImportedCount = 0;
        ErrorCount = 0;
        ImportErrors.Clear();
        ShowResults = false;
    }

    /// <summary>
    /// Copy all errors to clipboard.
    /// </summary>
    [RelayCommand]
    public void CopyErrorsToClipboard()
    {
        if (ImportErrors.Count == 0)
        {
            NotificationService.ShowWarning("Warning", "No errors to copy.");
            return;
        }

        try
        {
            var errorText = string.Join("\n", ImportErrors);
            System.Windows.Clipboard.SetText(errorText);
            NotificationService.ShowSuccess("Success", "Errors copied to clipboard.");
        }
        catch (Exception ex)
        {
            NotificationService.ShowError("Error", $"Failed to copy: {ex.Message}");
        }
    }
}
