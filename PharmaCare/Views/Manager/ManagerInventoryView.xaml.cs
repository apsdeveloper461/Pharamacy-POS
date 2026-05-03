using System.Windows.Controls;
using PharmaCare.ViewModels.Manager;

namespace PharmaCare.Views.Manager;

/// <summary>
/// Interaction logic for ManagerInventoryView.xaml
/// </summary>
public partial class ManagerInventoryView : UserControl
{
    public ManagerInventoryView()
    {
        InitializeComponent();
        DataContext = new ManagerInventoryViewModel();
    }
}
