using EAD_Smester_Project.Core;
using EAD_Smester_Project.Models;
using System.Windows.Input;

namespace EAD_Smester_Project.ViewModels;

public sealed class DashboardViewModel : ObservableObject
{
    private readonly Action _openProductsAction;
    private readonly Action _openBillingAction;
    private readonly Action _openOrderHistoryAction;
    private readonly Action _logoutAction;

    public DashboardViewModel(User user, Action openProductsAction, Action openBillingAction, Action openOrderHistoryAction, Action logoutAction)
    {
        CurrentUser = user;
        _openProductsAction = openProductsAction;
        _openBillingAction = openBillingAction;
        _openOrderHistoryAction = openOrderHistoryAction;
        _logoutAction = logoutAction;

        OpenProductsCommand = new RelayCommand(OpenProducts);
        OpenBillingCommand = new RelayCommand(OpenBilling);
        OpenOrderHistoryCommand = new RelayCommand(OpenOrderHistory);
        LogoutCommand = new RelayCommand(Logout);
    }

    public User CurrentUser { get; }

    public string WelcomeText => $"Welcome, {CurrentUser.Username} ({CurrentUser.Role?.Name ?? "No Role"})";

    public ICommand OpenProductsCommand { get; }
    public ICommand OpenBillingCommand { get; }
    public ICommand OpenOrderHistoryCommand { get; }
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

    private void Logout()
    {
        _logoutAction();
    }
}
