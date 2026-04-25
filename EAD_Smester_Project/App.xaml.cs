using EAD_Smester_Project.Data;
using EAD_Smester_Project.Services;
using System.Windows;

namespace EAD_Smester_Project
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var dbContextFactory = new AppDbContextFactory();
            DatabaseInitializer.Initialize(dbContextFactory);

            var authService = new AuthService(dbContextFactory);
            var mainWindow = new MainWindow(authService);
            mainWindow.Show();
        }
    }
}
