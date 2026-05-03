using System.Windows.Controls;
using System.Windows.Input;
using PharmaCare.ViewModels;

namespace PharmaCare.Views.Cashier;

/// <summary>
/// Code-behind for POSView.
/// Sets DataContext to POSViewModel.
/// Handles dialog dismissal on background click.
/// </summary>
public partial class POSView : UserControl
{
    public POSView()
    {
        InitializeComponent();
        DataContext = new POSViewModel();
    }

    // Close payment dialog when clicking on background overlay
    private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is Border border && border.Name == "")
        {
            var vm = DataContext as POSViewModel;
            if (vm?.CancelPaymentCommand.CanExecute(null) == true)
                vm.CancelPaymentCommand.Execute(null);
        }
    }
}
