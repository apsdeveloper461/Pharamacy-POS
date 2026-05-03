using System.Windows;
using PharmaCare.ViewModels.Auth;

namespace PharmaCare.Views.Auth;

/// <summary>
/// Login view for authentication.
/// Handles password box binding programmatically (since PasswordBox doesn't support direct binding).
/// </summary>
public partial class LoginView : Window
{
    public LoginView()
    {
        InitializeComponent();
        DataContext = new LoginViewModel(this);
        
        // Subscribe to password box changes and pass to ViewModel
        PasswordBox.PasswordChanged += PasswordBox_PasswordChanged;
    }

    /// <summary>
    /// Handles password box text changes by passing to ViewModel.
    /// </summary>
    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel viewModel)
        {
            viewModel.Password = PasswordBox.Password;
        }
    }
}
