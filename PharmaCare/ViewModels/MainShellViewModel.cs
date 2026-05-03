using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PharmaCare.Helpers;
using PharmaCare.Views.Cashier;
using PharmaCare.Views.Manager;
using PharmaCare.Views.Products;
using PharmaCare.Views.Admin;
using System.Windows;

namespace PharmaCare.ViewModels;

/// <summary>
/// ViewModel for the main application shell.
/// Handles navigation, role-based visibility, and session management.
/// </summary>
public partial class MainShellViewModel : BaseViewModel
{
    private object? _currentView;

    public MainShellViewModel()
    {
        LoadRoleVisibility();
        InitializeDefaultView();
    }

    /// <summary>
    /// Currently displayed view/page.
    /// </summary>
    public object? CurrentView
    {
        get => _currentView;
        set => SetProperty(ref _currentView, value);
    }

    /// <summary>
    /// Current user's full name (from session).
    /// </summary>
    [ObservableProperty]
    private string currentUserName = SessionManager.CurrentUser?.FullName ?? "Not Logged In";

    /// <summary>
    /// Current user's role (Admin, Cashier, Manager).
    /// </summary>
    [ObservableProperty]
    private string currentUserRole = SessionManager.CurrentRole;

    /// <summary>
    /// Current page title shown in topbar.
    /// </summary>
    [ObservableProperty]
    private string pageTitle = "Welcome";

    /// <summary>
    /// Visibility for Admin-only menu items.
    /// </summary>
    [ObservableProperty]
    private Visibility isAdminVisible = SessionManager.IsAdmin ? Visibility.Visible : Visibility.Collapsed;

    /// <summary>
    /// Visibility for Admin or Manager menu items.
    /// </summary>
    [ObservableProperty]
    private Visibility isAdminOrManagerVisible = (SessionManager.IsAdmin || SessionManager.IsManager) ? Visibility.Visible : Visibility.Collapsed;

    /// <summary>
    /// Visibility for users who can view all orders (Admin, Manager, Cashier).
    /// </summary>
    [ObservableProperty]
    private Visibility canViewOrdersVisible = (SessionManager.IsAdmin || SessionManager.IsManager || SessionManager.IsCashier) ? Visibility.Visible : Visibility.Collapsed;

    /// <summary>
    /// Reloads role-based visibility after session changes.
    /// </summary>
    private void LoadRoleVisibility()
    {
        IsAdminVisible = SessionManager.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
        IsAdminOrManagerVisible = (SessionManager.IsAdmin || SessionManager.IsManager) ? Visibility.Visible : Visibility.Collapsed;
        CanViewOrdersVisible = (SessionManager.IsAdmin || SessionManager.IsManager || SessionManager.IsCashier) ? Visibility.Visible : Visibility.Collapsed;

        CurrentUserName = SessionManager.CurrentUser?.FullName ?? "Unknown";
        CurrentUserRole = SessionManager.CurrentRole;
    }

    private void InitializeDefaultView()
    {
        if (SessionManager.IsAdmin)
        {
            CurrentView = new DashboardView();
            PageTitle = "Dashboard";
            return;
        }

        if (SessionManager.IsManager)
        {
            CurrentView = new ManagerDashboardView();
            PageTitle = "Dashboard";
            return;
        }

        if (SessionManager.IsCashier)
        {
            CurrentView = new POSView();
            PageTitle = "Orders";
            return;
        }

        CurrentView = null;
    }

    /// <summary>
    /// Navigates to a page based on role and page name.
    /// </summary>
    [RelayCommand]
    public void Navigate(string? page)
    {
        if (string.IsNullOrEmpty(page))
            return;

        PageTitle = page switch
        {
            "Dashboard" => "Dashboard",
            "Products" => "Product Catalog",
            "Orders" => "Orders",
            "Inventory" => "Inventory Management",
            "CsvImport" => "Bulk Import Products",
            "Reports" => "Reports",
            "Users" => "User Management",
            "Settings" => "Settings",
            _ => "PharmaCare"
        };

        CurrentView = page switch
        {
            "Dashboard" => SessionManager.IsAdmin ? new DashboardView() : new ManagerDashboardView(),
            "Products" => new ProductManagementView(),
            "Orders" => new POSView(),
            "Inventory" => new ManagerInventoryView(),
            "CsvImport" => new CSVImportView(),
            "Users" => new DashboardView(),
            "Settings" => new DashboardView(),
            _ => CurrentView
        };
    }

    /// <summary>
    /// Logs out the current user and returns to login.
    /// </summary>
    [RelayCommand]
    public void Logout()
    {
        SessionManager.Clear();
        NotificationService.ShowInfo("Logout", "You have been logged out successfully.");
        
        // TODO: Navigate to LoginView in Phase 3
        Application.Current.Shutdown();
    }
}
