using System.Windows.Controls;
using PharmaCare.ViewModels.Admin;

namespace PharmaCare.Views.Admin;

/// <summary>
/// Interaction logic for DashboardView.xaml
/// </summary>
public partial class DashboardView : UserControl
{
    public DashboardView()
    {
        InitializeComponent();
        DataContext = new AdminDashboardViewModel();
    }
}
