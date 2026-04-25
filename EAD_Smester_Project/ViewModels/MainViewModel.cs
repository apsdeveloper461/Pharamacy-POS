using EAD_Smester_Project.Core;
using EAD_Smester_Project.Models;
using EAD_Smester_Project.Services;

namespace EAD_Smester_Project.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private readonly IAuthService _authService;
    private readonly IProductService _productService;
    private readonly IOrderService _orderService;
    private ObservableObject _currentViewModel;
    private User? _loggedInUser;

    public MainViewModel(IAuthService authService, IProductService productService, IOrderService orderService)
    {
        _authService = authService;
        _productService = productService;
        _orderService = orderService;
        _currentViewModel = CreateLoginViewModel();
    }

    public ObservableObject CurrentViewModel
    {
        get => _currentViewModel;
        private set => SetProperty(ref _currentViewModel, value);
    }

    private LoginViewModel CreateLoginViewModel()
    {
        return new LoginViewModel(_authService, OnLoginSuccess);
    }

    private void OnLoginSuccess(User user)
    {
        _loggedInUser = user;
        CurrentViewModel = new DashboardViewModel(user, OpenProducts, OpenBilling, OnLogout);
    }

    private void OpenProducts()
    {
        CurrentViewModel = new ProductManagementViewModel(_productService, BackToDashboard);
    }

    private void OpenBilling()
    {
        if (_loggedInUser is null)
        {
            return;
        }

        CurrentViewModel = new BillingViewModel(_loggedInUser, _productService, _orderService, BackToDashboard);
    }

    private void BackToDashboard()
    {
        if (_loggedInUser is null)
        {
            CurrentViewModel = CreateLoginViewModel();
            return;
        }

        CurrentViewModel = new DashboardViewModel(_loggedInUser, OpenProducts, OpenBilling, OnLogout);
    }

    private void OnLogout()
    {
        _loggedInUser = null;
        CurrentViewModel = CreateLoginViewModel();
    }
}
