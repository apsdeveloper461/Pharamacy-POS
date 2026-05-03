using System.Windows.Controls;
using PharmaCare.ViewModels.Manager;

namespace PharmaCare.Views.Manager;

/// <summary>
/// Interaction logic for ManagerDashboardView.xaml
/// </summary>
public partial class ManagerDashboardView : UserControl
{
    public ManagerDashboardView()
    {
        InitializeComponent();
        DataContext = new ManagerDashboardViewModel();
    }
}
