using EAD_Smester_Project.Core;
using EAD_Smester_Project.Models;
using EAD_Smester_Project.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.IO;

namespace EAD_Smester_Project.ViewModels;

public sealed class OrderHistoryViewModel : ObservableObject
{
    private readonly IOrderHistoryService _orderHistoryService;
    private readonly IPdfService _pdfService;
    private readonly Action<Order> _viewOrderDetailsAction;
    private readonly Action _backAction;

    private Order? _selectedOrder;
    private BitmapImage? _selectedOrderQrCode;

    public OrderHistoryViewModel(IOrderHistoryService orderHistoryService, IPdfService pdfService, Action<Order> viewOrderDetailsAction, Action backAction)
    {
        _orderHistoryService = orderHistoryService;
        _pdfService = pdfService;
        _viewOrderDetailsAction = viewOrderDetailsAction;
        _backAction = backAction;

        Orders = new ObservableCollection<Order>();

        BackCommand = new RelayCommand(Back);
        ViewDetailsCommand = new RelayCommand(ViewDetails, () => SelectedOrder is not null);

        LoadOrders();
    }

    public ObservableCollection<Order> Orders { get; }

    public Order? SelectedOrder
    {
        get => _selectedOrder;
        set
        {
            if (SetProperty(ref _selectedOrder, value))
            {
                (ViewDetailsCommand as RelayCommand)?.RaiseCanExecuteChanged();
                OnPropertyChanged(nameof(SelectedOrderSummary));
            }
        }
    }

    public BitmapImage? SelectedOrderQrCode
    {
        get => _selectedOrderQrCode;
        private set => SetProperty(ref _selectedOrderQrCode, value);
    }

    public string SelectedOrderSummary =>
        SelectedOrder is null
            ? "Select an order to view details"
            : $"Order #{SelectedOrder.Id:D6} | {SelectedOrder.OrderDate:yyyy-MM-dd HH:mm} | {SelectedOrder.User?.Username} | Total: {SelectedOrder.Total:C}";

    public ICommand BackCommand { get; }
    public ICommand ViewDetailsCommand { get; }

    private void LoadOrders()
    {
        Orders.Clear();

        foreach (var order in _orderHistoryService.GetRecentOrders(50))
        {
            Orders.Add(order);
        }
    }

    private void ViewDetails()
    {
        if (SelectedOrder is null)
        {
            return;
        }

        _viewOrderDetailsAction(SelectedOrder);
    }

    private void Back()
    {
        _backAction();
    }
}
