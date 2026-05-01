using EAD_Smester_Project.Core;
using EAD_Smester_Project.Models;
using System.Windows.Input;

namespace EAD_Smester_Project.ViewModels;

public sealed class DashboardViewModel : ObservableObject
{
    private readonly Action _openProductsAction;
    private readonly Action _openBillingAction;
    private readonly Action _openOrderHistoryAction;
    private readonly Action _openReportsAction;
    private readonly Action _openUserManagementAction;
    private readonly Action _logoutAction;

    private const string AdminRole = "Admin";
    private const string CashierRole = "Cashier";
    private const string ManagerRole = "Manager";

    public DashboardViewModel(User user, Action openProductsAction, Action openBillingAction, Action openOrderHistoryAction, Action openReportsAction, Action openUserManagementAction, Action logoutAction)
    {
        CurrentUser = user;
        _openProductsAction = openProductsAction;
        _openBillingAction = openBillingAction;
        _openOrderHistoryAction = openOrderHistoryAction;
        _openReportsAction = openReportsAction;
        _openUserManagementAction = openUserManagementAction;
        _logoutAction = logoutAction;

        OpenProductsCommand = new RelayCommand(OpenProducts, () => CanAccessProducts);
        OpenBillingCommand = new RelayCommand(OpenBilling, () => CanAccessBilling);
        OpenOrderHistoryCommand = new RelayCommand(OpenOrderHistory, () => CanAccessOrders);
        OpenReportsCommand = new RelayCommand(OpenReports, () => CanAccessReports);
        OpenUserManagementCommand = new RelayCommand(OpenUserManagement, () => CanAccessUsers);
        LogoutCommand = new RelayCommand(Logout);
    }

    public User CurrentUser { get; }

    public string WelcomeText => $"Welcome, {CurrentUser.Username}";

    public string RoleName => CurrentUser.Role?.Name ?? "No Role";

    public bool CanAccessProducts => IsInRole(AdminRole) || IsInRole(ManagerRole);

    public bool CanAccessBilling => IsInRole(AdminRole) || IsInRole(CashierRole);

    public bool CanAccessOrders => IsInRole(AdminRole) || IsInRole(CashierRole) || IsInRole(ManagerRole);

    public bool CanAccessReports => IsInRole(AdminRole) || IsInRole(ManagerRole);

    public bool CanAccessUsers => IsInRole(AdminRole);

    public ICommand OpenProductsCommand { get; }
    public ICommand OpenBillingCommand { get; }
    public ICommand OpenOrderHistoryCommand { get; }
    public ICommand OpenReportsCommand { get; }

    public ICommand OpenUserManagementCommand { get; }
    public ICommand LogoutCommand { get; }

    private void OpenProducts()
    {
        _openProductsAction();
    }

    private void OpenBilling()
    {
        _openBillingAction();
    }

    private void OpenOrderHistory()
    {
        _openOrderHistoryAction();
    }

    private void OpenReports()
    {
        _openReportsAction();
    }

    private void OpenUserManagement()
    {
        _openUserManagementAction();
    }

    private void Logout()
    {
        _logoutAction();
    }

    private bool IsInRole(string roleName)
    {
        return string.Equals(CurrentUser.Role?.Name, roleName, StringComparison.OrdinalIgnoreCase);
    }
}
