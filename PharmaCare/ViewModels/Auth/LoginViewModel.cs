using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;
using PharmaCare.Data;
using PharmaCare.Helpers;
using PharmaCare.Views.Auth;
using PharmaCare.Views.Shell;

namespace PharmaCare.ViewModels.Auth;

/// <summary>
/// ViewModel for login screen.
/// Handles email/password validation and authentication.
/// </summary>
public partial class LoginViewModel : BaseViewModel
{
    private readonly LoginView _loginView;

    [ObservableProperty]
    private string email = "";

    [ObservableProperty]
    private string password = "";

    [ObservableProperty]
    private string emailError = "";

    [ObservableProperty]
    private string passwordError = "";

    [ObservableProperty]
    private string loginError = "";

    [ObservableProperty]
    private bool hasEmailError = false;

    [ObservableProperty]
    private bool hasPasswordError = false;

    [ObservableProperty]
    private bool hasLoginError = false;

    [ObservableProperty]
    private bool canLogin = false;

    [ObservableProperty]
    private bool isLoading = false;

    public LoginViewModel(LoginView loginView)
    {
        _loginView = loginView;
    }

    /// <summary>
    /// Validates email and password fields.
    /// Updates CanLogin based on validation results.
    /// </summary>
    public void ValidateFields()
    {
        ClearAllErrors();
        HasEmailError = false;
        HasPasswordError = false;
        HasLoginError = false;

        // Email validation
        if (ValidationHelper.IsEmpty(Email))
        {
            EmailError = "Email is required";
            HasEmailError = true;
            AddError(nameof(Email), EmailError);
        }
        else if (!ValidationHelper.IsValidEmail(Email))
        {
            EmailError = "Please enter a valid email address";
            HasEmailError = true;
            AddError(nameof(Email), EmailError);
        }
        else
        {
            ClearErrors(nameof(Email));
        }

        // Password validation
        if (ValidationHelper.IsEmpty(Password))
        {
            PasswordError = "Password is required";
            HasPasswordError = true;
            AddError(nameof(Password), PasswordError);
        }
        else if (!ValidationHelper.IsValidPassword(Password))
        {
            PasswordError = "Password must be at least 6 characters";
            HasPasswordError = true;
            AddError(nameof(Password), PasswordError);
        }
        else
        {
            ClearErrors(nameof(Password));
        }

        CanLogin = !HasEmailError && !HasPasswordError;
    }

    /// <summary>
    /// Executes login with email and password.
    /// Authenticates against database using AuthService.
    /// Routes to MainShell on success.
    /// </summary>
    [RelayCommand]
    public async Task Login()
    {
        ValidateFields();

        if (!CanLogin)
            return;

        IsLoading = true;
        HasLoginError = false;
        LoginError = "";

        try
        {
            var authService = new AuthService();
            var user = await authService.AuthenticateAsync(Email, Password);

            if (user == null)
            {
                HasLoginError = true;
                LoginError = "Invalid email or password. Please try again.";
                IsLoading = false;
                return;
            }

            if (!user.IsActive)
            {
                HasLoginError = true;
                LoginError = "Your account has been deactivated. Contact administrator.";
                IsLoading = false;
                return;
            }

            // Set session with logged-in user
            SessionManager.CurrentUser = user;

            // Show success notification
            NotificationService.ShowSuccess("Login Successful", $"Welcome, {user.FullName}!");

            // Open MainShell and close LoginView
            MainShell mainShell = new MainShell();
            mainShell.Show();
            _loginView.Close();
        }
        catch (Exception ex)
        {
            HasLoginError = true;
            LoginError = $"Login failed: {ex.Message}";
            System.Diagnostics.Debug.WriteLine($"Login error: {ex}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// Watches Email property and re-validates on change.
    /// </summary>
    partial void OnEmailChanged(string value)
    {
        ValidateFields();
    }

    /// <summary>
    /// Watches Password property and re-validates on change.
    /// </summary>
    partial void OnPasswordChanged(string value)
    {
        ValidateFields();
    }
}
