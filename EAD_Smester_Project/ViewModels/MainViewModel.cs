using EAD_Smester_Project.Core;
using EAD_Smester_Project.Models;
using EAD_Smester_Project.Services;
using System.Windows.Input;

namespace EAD_Smester_Project.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private readonly IAuthService _authService;
    private readonly IProductService _productService;
    private readonly IOrderService _orderService;
    private readonly IPdfService _pdfService;
    private readonly IOrderHistoryService _orderHistoryService;
    private readonly IReportService _reportService;
    private readonly IUserService _userService;
    private readonly RelayCommand _navigateDashboardCommand;
    private readonly RelayCommand _navigateProductsCommand;
    private readonly RelayCommand _navigateBillingCommand;
    private readonly RelayCommand _navigateOrdersCommand;
    private readonly RelayCommand _navigateReportsCommand;
    private readonly RelayCommand _navigateUsersCommand;
    private readonly RelayCommand _logoutCommand;
    private ObservableObject _currentViewModel;
    private User? _loggedInUser;
    private bool _isSidebarExpanded = true;
    private string _currentPageKey = PageKeys.Login;
    private string _currentPageTitle = "Sign In";

    private const string AdminRole = "Admin";
    private const string CashierRole = "Cashier";
    private const string ManagerRole = "Manager";

    private static class PageKeys
    {
        public const string Login = "Login";
        public const string Dashboard = "Dashboard";
        public const string Products = "Products";
        public const string BulkImport = "BulkImport";
        public const string Billing = "Billing";
        public const string Orders = "Orders";
        public const string Reports = "Reports";
        public const string Users = "Users";
    }

    public MainViewModel(IAuthService authService, IProductService productService, IOrderService orderService, IPdfService pdfService, IOrderHistoryService orderHistoryService, IReportService reportService, IUserService userService)
    {
        _authService = authService;
        _productService = productService;
        _orderService = orderService;
        _pdfService = pdfService;
        _orderHistoryService = orderHistoryService;
        _reportService = reportService;
        _userService = userService;
        _navigateDashboardCommand = new RelayCommand(OpenDashboard, () => IsAuthenticated);
        _navigateProductsCommand = new RelayCommand(OpenProducts, () => IsAuthenticated && CanAccessProducts);
        _navigateBillingCommand = new RelayCommand(OpenBilling, () => IsAuthenticated && CanAccessBilling);
        _navigateOrdersCommand = new RelayCommand(OpenOrderHistory, () => IsAuthenticated && CanAccessOrders);
        _navigateReportsCommand = new RelayCommand(OpenReports, () => IsAuthenticated && CanAccessReports);
        _navigateUsersCommand = new RelayCommand(OpenUserManagement, () => IsAuthenticated && CanAccessUsers);
        _logoutCommand = new RelayCommand(OnLogout, () => IsAuthenticated);
        _currentViewModel = CreateLoginViewModel();
    }

    public ObservableObject CurrentViewModel
    {
        get => _currentViewModel;
        private set => SetProperty(ref _currentViewModel, value);
    }

    public bool IsSidebarExpanded
    {
        get => _isSidebarExpanded;
        set
        {
            if (SetProperty(ref _isSidebarExpanded, value))
            {
                OnPropertyChanged(nameof(SidebarWidth));
            }
        }
    }

    public double SidebarWidth => IsAuthenticated ? (IsSidebarExpanded ? 240 : 72) : 0;

    public bool IsAuthenticated => _loggedInUser is not null;

    public string CurrentUserName => _loggedInUser?.Username ?? string.Empty;

    public string CurrentUserRole => _loggedInUser?.Role?.Name ?? string.Empty;

    public string CurrentPageKey
    {
        get => _currentPageKey;
        private set
        {
            if (SetProperty(ref _currentPageKey, value))
            {
                OnPropertyChanged(nameof(IsDashboardActive));
                OnPropertyChanged(nameof(IsProductsActive));
                OnPropertyChanged(nameof(IsBillingActive));
                OnPropertyChanged(nameof(IsOrdersActive));
                OnPropertyChanged(nameof(IsReportsActive));
                OnPropertyChanged(nameof(IsUsersActive));
            }
        }
    }

    public string CurrentPageTitle
    {
        get => _currentPageTitle;
        private set => SetProperty(ref _currentPageTitle, value);
    }

    public bool CanAccessProducts => IsInRole(AdminRole) || IsInRole(ManagerRole);

    public bool CanAccessBilling => IsInRole(AdminRole) || IsInRole(CashierRole);

    public bool CanAccessOrders => IsInRole(AdminRole) || IsInRole(CashierRole) || IsInRole(ManagerRole);

    public bool CanAccessReports => IsInRole(AdminRole) || IsInRole(ManagerRole);

    public bool CanAccessUsers => IsInRole(AdminRole);

    public bool IsDashboardActive => CurrentPageKey == PageKeys.Dashboard;

    public bool IsProductsActive => CurrentPageKey == PageKeys.Products;

    public bool IsBillingActive => CurrentPageKey == PageKeys.Billing;

    public bool IsOrdersActive => CurrentPageKey == PageKeys.Orders;

    public bool IsReportsActive => CurrentPageKey == PageKeys.Reports;

    public bool IsUsersActive => CurrentPageKey == PageKeys.Users;

    public ICommand NavigateDashboardCommand => _navigateDashboardCommand;

    public ICommand NavigateProductsCommand => _navigateProductsCommand;

    public ICommand NavigateBillingCommand => _navigateBillingCommand;

    public ICommand NavigateOrdersCommand => _navigateOrdersCommand;

    public ICommand NavigateReportsCommand => _navigateReportsCommand;

    public ICommand NavigateUsersCommand => _navigateUsersCommand;

    public ICommand LogoutCommand => _logoutCommand;

    public bool TryPersistCurrentChanges()
    {
        return CurrentViewModel switch
        {
            ProductManagementViewModel productViewModel => productViewModel.TrySavePendingChanges(),
            UserManagementViewModel userViewModel => userViewModel.TrySavePendingChanges(),
            _ => true
        };
    }

    private LoginViewModel CreateLoginViewModel()
    {
        return new LoginViewModel(_authService, OnLoginSuccess);
    }

    private void OnLoginSuccess(User user)
    {
        SetLoggedInUser(user);
        OpenDashboard();
    }

    private void OpenDashboard()
    {
        if (_loggedInUser is null)
        {
            return;
        }

        SetCurrentView(new DashboardViewModel(_loggedInUser, OpenProducts, OpenBilling, OpenOrderHistory, OpenReports, OpenUserManagement, OnLogout), PageKeys.Dashboard, "Dashboard");
    }

    private void OpenProducts()
    {
        SetCurrentView(new ProductManagementViewModel(_productService, BackToDashboard, OpenBulkImport), PageKeys.Products, "Products");
    }

    private void OpenBulkImport()
    {
        SetCurrentView(new BulkImportViewModel(_productService, OpenProducts), PageKeys.BulkImport, "Bulk Product Import");
    }

    private void OpenBilling()
    {
        if (_loggedInUser is null)
        {
            return;
        }

        SetCurrentView(new BillingViewModel(_loggedInUser, _productService, _orderService, BackToDashboard, ViewOrderDetails), PageKeys.Billing, "Billing");
    }

    private void OpenOrderHistory()
    {
        SetCurrentView(new OrderHistoryViewModel(_orderHistoryService, _pdfService, ViewOrderDetails, BackToDashboard), PageKeys.Orders, "Order History");
    }

    private void ViewOrderDetails(Order order)
    {
        SetCurrentView(new OrderDetailsViewModel(order, _pdfService, BackToOrderHistory), PageKeys.Orders, "Order Details");
    }

    private void BackToOrderHistory()
    {
        OpenOrderHistory();
    }

    private void OpenReports()
    {
        SetCurrentView(new ReportsViewModel(_reportService, BackToDashboard), PageKeys.Reports, "Reports & Analytics");
    }

    private void OpenUserManagement()
    {
        SetCurrentView(new UserManagementViewModel(_userService, BackToDashboard), PageKeys.Users, "User Management");
    }

    private void BackToDashboard()
    {
        if (_loggedInUser is null)
        {
            SetCurrentView(CreateLoginViewModel(), PageKeys.Login, "Sign In");
            return;
        }

        OpenDashboard();
    }

    private void OnLogout()
    {
        SetLoggedInUser(null);
        SetCurrentView(CreateLoginViewModel(), PageKeys.Login, "Sign In");
    }

    private void SetCurrentView(ObservableObject viewModel, string pageKey, string pageTitle)
    {
        CurrentViewModel = viewModel;
        CurrentPageKey = pageKey;
        CurrentPageTitle = pageTitle;
    }

    private void SetLoggedInUser(User? user)
    {
        _loggedInUser = user;
        OnPropertyChanged(nameof(IsAuthenticated));
        OnPropertyChanged(nameof(CurrentUserName));
        OnPropertyChanged(nameof(CurrentUserRole));
        OnPropertyChanged(nameof(CanAccessProducts));
        OnPropertyChanged(nameof(CanAccessBilling));
        OnPropertyChanged(nameof(CanAccessOrders));
        OnPropertyChanged(nameof(CanAccessReports));
        OnPropertyChanged(nameof(CanAccessUsers));
        OnPropertyChanged(nameof(SidebarWidth));
        _navigateDashboardCommand.RaiseCanExecuteChanged();
        _navigateProductsCommand.RaiseCanExecuteChanged();
        _navigateBillingCommand.RaiseCanExecuteChanged();
        _navigateOrdersCommand.RaiseCanExecuteChanged();
        _navigateReportsCommand.RaiseCanExecuteChanged();
        _navigateUsersCommand.RaiseCanExecuteChanged();
        _logoutCommand.RaiseCanExecuteChanged();
    }

    private bool IsInRole(string roleName)
    {
        return string.Equals(_loggedInUser?.Role?.Name, roleName, StringComparison.OrdinalIgnoreCase);
    }
}
