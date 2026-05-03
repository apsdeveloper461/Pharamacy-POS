using System.Windows;
using PharmaCare.ViewModels;

namespace PharmaCare.Views.Shell;

/// <summary>
/// Main application window with sidebar and top bar.
/// Only InitializeComponent and DataContext binding - no logic (MVVM pure).
/// </summary>
public partial class MainShell : Window
{
    public MainShell()
    {
        InitializeComponent();
        // Set the DataContext to MainShellViewModel for data binding
        DataContext = new MainShellViewModel();
    }
}
