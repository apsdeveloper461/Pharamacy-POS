using EAD_Smester_Project.Core;
using EAD_Smester_Project.Models;
using EAD_Smester_Project.Services;

namespace EAD_Smester_Project.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private readonly IAuthService _authService;
    private ObservableObject _currentViewModel;

    public MainViewModel(IAuthService authService)
    {
        _authService = authService;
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
        CurrentViewModel = new DashboardViewModel(user, OnLogout);
    }

    private void OnLogout()
    {
        CurrentViewModel = CreateLoginViewModel();
    }
}
