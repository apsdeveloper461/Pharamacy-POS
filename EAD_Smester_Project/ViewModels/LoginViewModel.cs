using EAD_Smester_Project.Core;
using EAD_Smester_Project.Models;
using EAD_Smester_Project.Services;
using System.Windows.Input;

namespace EAD_Smester_Project.ViewModels;

public sealed class LoginViewModel : ObservableObject
{
    private readonly IAuthService _authService;
    private readonly Action<User> _onLoginSuccess;
    private readonly RelayCommand _loginCommand;

    private string _username = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;

    public LoginViewModel(IAuthService authService, Action<User> onLoginSuccess)
    {
        _authService = authService;
        _onLoginSuccess = onLoginSuccess;

        _loginCommand = new RelayCommand(Login, CanLogin);
        LoginCommand = _loginCommand;
    }

    public string Username
    {
        get => _username;
        set
        {
            if (SetProperty(ref _username, value))
            {
                _loginCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            if (SetProperty(ref _password, value))
            {
                _loginCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        private set => SetProperty(ref _errorMessage, value);
    }

    public ICommand LoginCommand { get; }

    private bool CanLogin()
    {
        return !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password);
    }

    private void Login()
    {
        ErrorMessage = string.Empty;

        if (!_authService.TryLogin(Username, Password, out var user, out var validationMessage))
        {
            ErrorMessage = validationMessage;
            return;
        }

        _onLoginSuccess(user!);
    }
}
