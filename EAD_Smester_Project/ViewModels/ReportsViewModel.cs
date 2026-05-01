using EAD_Smester_Project.Core;
using EAD_Smester_Project.Models;
using EAD_Smester_Project.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace EAD_Smester_Project.ViewModels;

public sealed class ReportsViewModel : ObservableObject
{
    private readonly IReportService _reportService;
    private readonly Action _backAction;

    private decimal _totalRevenue;
    private int _totalOrders;
    private decimal _totalTax;
    private DateTime _reportFromDate;
    private DateTime _reportToDate;

    public ReportsViewModel(IReportService reportService, Action backAction)
    {
        _reportService = reportService;
        _backAction = backAction;

        _reportFromDate = DateTime.Now.AddMonths(-1);
        _reportToDate = DateTime.Now;

        BestSellingProducts = new ObservableCollection<ProductSalesInfo>();
        LowStockProducts = new ObservableCollection<Product>();
        DailySalesData = new ObservableCollection<SalesReport>();

        BackCommand = new RelayCommand(Back);
        RefreshCommand = new RelayCommand(Refresh);

        LoadReports();
    }

    public ObservableCollection<ProductSalesInfo> BestSellingProducts { get; }
    public ObservableCollection<Product> LowStockProducts { get; }
    public ObservableCollection<SalesReport> DailySalesData { get; }

    public decimal TotalRevenue
    {
        get => _totalRevenue;
        private set => SetProperty(ref _totalRevenue, value);
    }

    public int TotalOrders
    {
        get => _totalOrders;
        private set => SetProperty(ref _totalOrders, value);
    }

    public decimal TotalTax
    {
        get => _totalTax;
        private set => SetProperty(ref _totalTax, value);
    }

    public DateTime ReportFromDate
    {
        get => _reportFromDate;
        set => SetProperty(ref _reportFromDate, value);
    }

    public DateTime ReportToDate
    {
        get => _reportToDate;
        set => SetProperty(ref _reportToDate, value);
    }

    public ICommand BackCommand { get; }
    public ICommand RefreshCommand { get; }

    private void LoadReports()
    {
        if (ReportFromDate > ReportToDate)
        {
            ReportToDate = ReportFromDate;
        }

        TotalRevenue = _reportService.GetTotalRevenue(ReportFromDate, ReportToDate);
        TotalOrders = _reportService.GetTotalOrders(ReportFromDate, ReportToDate);
        TotalTax = _reportService.GetTotalTax(ReportFromDate, ReportToDate);

        BestSellingProducts.Clear();
        foreach (var product in _reportService.GetBestSellingProducts(10, ReportFromDate, ReportToDate))
        {
            BestSellingProducts.Add(product);
        }

        LowStockProducts.Clear();
        foreach (var product in _reportService.GetLowStockProducts(20))
        {
            LowStockProducts.Add(product);
        }

        DailySalesData.Clear();
        foreach (var report in _reportService.GetDailySalesReport(30, ReportFromDate, ReportToDate))
        {
            DailySalesData.Add(report);
        }
    }

    private void Refresh()
    {
        LoadReports();
    }

    private void Back()
    {
        _backAction();
    }
}
