using EAD_Smester_Project.Core;
using EAD_Smester_Project.Models;
using System.Windows.Input;

namespace EAD_Smester_Project.ViewModels;

public sealed class DashboardViewModel : ObservableObject
{
    private readonly Action _logoutAction;

    public DashboardViewModel(User user, Action logoutAction)
    {
        CurrentUser = user;
        _logoutAction = logoutAction;
        LogoutCommand = new RelayCommand(Logout);
    }

    public User CurrentUser { get; }

    public string WelcomeText => $"Welcome, {CurrentUser.Username} ({CurrentUser.Role?.Name ?? "No Role"})";

    public ICommand LogoutCommand { get; }

    private void Logout()
    {
        _logoutAction();
    }
}
