using PharmaCare.Data;
using PharmaCare.Helpers;
using PharmaCare.Models;

namespace PharmaCare.Data;

/// <summary>
/// Seeds the database with initial users and products for testing and demo purposes.
/// Creates:
/// - 1 Admin user
/// - 1 Cashier user
/// - 1 Manager user
/// - 10 sample pharmacy products
/// Called on application startup if database is empty.
/// </summary>
public static class DataSeeder
{
    public static async Task SeedDataAsync(AppDbContext context)
    {
        try
        {
            // Check if database already has users
            if (context.Users.Any())
                return;

            // Create seed users
            var admin = new User
            {
                FullName = "Admin User",
                Email = "admin@pharmacare.com",
                PasswordHash = PasswordHasher.HashPassword("admin123"),
                Role = "Admin",
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            var cashier = new User
            {
                FullName = "Cashier User",
                Email = "cashier@pharmacare.com",
                PasswordHash = PasswordHasher.HashPassword("cashier123"),
                Role = "Cashier",
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            var manager = new User
            {
                FullName = "Manager User",
                Email = "manager@pharmacare.com",
                PasswordHash = PasswordHasher.HashPassword("manager123"),
                Role = "Manager",
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            await context.Users.AddRangeAsync(admin, cashier, manager);
            await context.SaveChangesAsync();

            // Create seed products
            var products = new List<Product>
            {
                new()
                {
                    Name = "Panadol 500mg",
                    Category = "Painkiller",
                    Description = "Paracetamol 500mg tablets for pain relief",
                    Price = 150,
                    Stock = 100,
                    ExpiryDate = DateTime.Now.AddYears(2),
                    Manufacturer = "GSK",
                    Barcode = "BAR001",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                },
                new()
                {
                    Name = "Aspirin 100mg",
                    Category = "Painkiller",
                    Description = "Aspirin 100mg for heart health and pain relief",
                    Price = 120,
                    Stock = 150,
                    ExpiryDate = DateTime.Now.AddYears(2),
                    Manufacturer = "Bayer",
                    Barcode = "BAR002",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                },
                new()
                {
                    Name = "Amoxicillin 500mg",
                    Category = "Antibiotic",
                    Description = "Amoxicillin 500mg capsules for bacterial infections",
                    Price = 250,
                    Stock = 75,
                    ExpiryDate = DateTime.Now.AddYears(2),
                    Manufacturer = "Pfizer",
                    Barcode = "BAR003",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                },
                new()
                {
                    Name = "Cough Syrup",
                    Category = "Cold & Cough",
                    Description = "Cough syrup for dry and wet cough",
                    Price = 180,
                    Stock = 60,
                    ExpiryDate = DateTime.Now.AddYears(1),
                    Manufacturer = "Robitussin",
                    Barcode = "BAR004",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                },
                new()
                {
                    Name = "Vitamin C 1000mg",
                    Category = "Vitamin",
                    Description = "Vitamin C 1000mg tablets for immune support",
                    Price = 200,
                    Stock = 200,
                    ExpiryDate = DateTime.Now.AddYears(2),
                    Manufacturer = "Roche",
                    Barcode = "BAR005",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                },
                new()
                {
                    Name = "Multivitamin",
                    Category = "Vitamin",
                    Description = "Complete multivitamin with minerals",
                    Price = 350,
                    Stock = 80,
                    ExpiryDate = DateTime.Now.AddYears(2),
                    Manufacturer = "Centrum",
                    Barcode = "BAR006",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                },
                new()
                {
                    Name = "Insulin Injection",
                    Category = "Injection",
                    Description = "Insulin for diabetes management",
                    Price = 800,
                    Stock = 30,
                    ExpiryDate = DateTime.Now.AddYears(1),
                    Manufacturer = "Novo Nordisk",
                    Barcode = "BAR007",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                },
                new()
                {
                    Name = "Metformin 500mg",
                    Category = "Diabetes",
                    Description = "Metformin 500mg for diabetes management",
                    Price = 220,
                    Stock = 120,
                    ExpiryDate = DateTime.Now.AddYears(2),
                    Manufacturer = "Merck",
                    Barcode = "BAR008",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                },
                new()
                {
                    Name = "Blood Pressure Monitor",
                    Category = "Device",
                    Description = "Digital blood pressure monitoring device",
                    Price = 1500,
                    Stock = 15,
                    ExpiryDate = DateTime.Now.AddYears(3),
                    Manufacturer = "Omron",
                    Barcode = "BAR009",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                },
                new()
                {
                    Name = "Thermometer",
                    Category = "Device",
                    Description = "Digital thermometer for temperature measurement",
                    Price = 300,
                    Stock = 50,
                    ExpiryDate = DateTime.Now.AddYears(3),
                    Manufacturer = "Braun",
                    Barcode = "BAR010",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                }
            };

            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error seeding database: {ex.Message}");
        }
    }
}
