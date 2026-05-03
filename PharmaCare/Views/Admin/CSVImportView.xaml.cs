using System.Windows.Controls;
using PharmaCare.ViewModels;

namespace PharmaCare.Views.Admin;

/// <summary>
/// Code-behind for CSVImportView.
/// Sets DataContext to CSVImportViewModel.
/// </summary>
public partial class CSVImportView : UserControl
{
    public CSVImportView()
    {
        InitializeComponent();
        DataContext = new CSVImportViewModel();
    }
}
