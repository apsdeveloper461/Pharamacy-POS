using EAD_Smester_Project.Core;
using EAD_Smester_Project.Models;
using EAD_Smester_Project.Services;
using System.Windows.Input;
using System.Diagnostics;
using System.IO;

namespace EAD_Smester_Project.ViewModels;

public sealed class OrderDetailsViewModel : ObservableObject
{
    private readonly IPdfService _pdfService;
    private readonly Action _backAction;

    public OrderDetailsViewModel(Order order, IPdfService pdfService, Action backAction)
    {
        Order = order;
        _pdfService = pdfService;
        _backAction = backAction;

        GeneratePdfCommand = new RelayCommand(GeneratePdf);
        BackCommand = new RelayCommand(Back);
    }

    public Order Order { get; }

    public string OrderSummary =>
        $"Order #{Order.Id:D6} | {Order.OrderDate:yyyy-MM-dd HH:mm} | {Order.User?.Username} | Total: {Order.Total:C}";

    public ICommand GeneratePdfCommand { get; }
    public ICommand BackCommand { get; }

    private void GeneratePdf()
    {
        try
        {
            var documentsPath = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "PharmacyPOS", "Invoices");

            var filePath = _pdfService.GenerateOrderPdf(Order.Id, documentsPath);

            Process.Start(new ProcessStartInfo
            {
                FileName = filePath,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"Error generating PDF: {ex.Message}", "Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
    }

    private void Back()
    {
        _backAction();
    }
}
