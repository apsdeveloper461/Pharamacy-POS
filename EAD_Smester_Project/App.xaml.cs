using EAD_Smester_Project.Data;
using EAD_Smester_Project.Services;
using System.Windows;

namespace EAD_Smester_Project
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var dbContextFactory = new AppDbContextFactory();
            DatabaseInitializer.Initialize(dbContextFactory);

            var authService = new AuthService(dbContextFactory);
            var productService = new ProductService(dbContextFactory);
            var orderService = new OrderService(dbContextFactory);
            var pdfService = new PdfService(dbContextFactory);
            var orderHistoryService = new OrderHistoryService(dbContextFactory);
            var reportService = new ReportService(dbContextFactory);
            var userService = new UserService(dbContextFactory);

            var mainWindow = new MainWindow(authService, productService, orderService, pdfService, orderHistoryService, reportService, userService);
            mainWindow.Show();
        }
    }
}
