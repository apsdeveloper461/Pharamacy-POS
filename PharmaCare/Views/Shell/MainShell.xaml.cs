using System.Windows;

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
    }
}
