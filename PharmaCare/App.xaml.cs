using System.Windows;
using Microsoft.EntityFrameworkCore;
using PharmaCare.Data;

namespace PharmaCare;

/// <summary>
/// Application startup logic.
/// Initializes the database on startup with seed data if needed.
/// </summary>
public partial class App : Application
{
    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            // Initialize database and apply migrations
            await InitializeDatabaseAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Error initializing database: {ex.Message}",
                "Startup Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );
            Shutdown(1);
        }
    }

    private static async Task InitializeDatabaseAsync()
    {
        using (var context = new AppDbContext())
        {
            // Apply pending migrations
            await context.Database.MigrateAsync();

            // Seed initial data if database is empty
            await DataSeeder.SeedDataAsync(context);
        }
    }
}


