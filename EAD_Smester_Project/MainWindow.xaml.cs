using EAD_Smester_Project.Services;
using EAD_Smester_Project.ViewModels;
using System.Windows;

namespace EAD_Smester_Project
{
    public partial class MainWindow : Window
    {
        public MainWindow(IAuthService authService, IProductService productService, IOrderService orderService)
        {
            InitializeComponent();
            DataContext = new MainViewModel(authService, productService, orderService);
        }
    }
}