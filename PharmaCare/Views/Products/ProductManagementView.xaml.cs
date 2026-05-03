using System.Windows.Controls;
using PharmaCare.ViewModels;

namespace PharmaCare.Views.Products;

/// <summary>
/// Code-behind for ProductManagementView.
/// Sets DataContext to ProductManagementViewModel.
/// </summary>
public partial class ProductManagementView : UserControl
{
    public ProductManagementView()
    {
        InitializeComponent();
        DataContext = new ProductManagementViewModel();
    }
}
