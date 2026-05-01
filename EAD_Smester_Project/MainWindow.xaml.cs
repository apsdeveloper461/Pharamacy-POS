using EAD_Smester_Project.Services;
using EAD_Smester_Project.ViewModels;
using System.ComponentModel;
using System.Windows;

namespace EAD_Smester_Project
{
    public partial class MainWindow : Window
    {
        public MainWindow(IAuthService authService, IProductService productService, IOrderService orderService, IPdfService pdfService, IOrderHistoryService orderHistoryService, IReportService reportService, IUserService userService)
        {
            InitializeComponent();
            DataContext = new MainViewModel(authService, productService, orderService, pdfService, orderHistoryService, reportService, userService);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Window_Closing(object? sender, CancelEventArgs e)
        {
            if (DataContext is MainViewModel viewModel && !viewModel.TryPersistCurrentChanges())
            {
                e.Cancel = true;
            }
        }
    }
}