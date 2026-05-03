using EAD_Smester_Project.Data;
using EAD_Smester_Project.Models;
using Microsoft.EntityFrameworkCore;

namespace EAD_Smester_Project.Services;

public static class DatabaseInitializer
{
    public static void Initialize(AppDbContextFactory dbContextFactory)
    {
        using var dbContext = dbContextFactory.CreateDbContext();
        
        // Only create the database if it doesn't exist
        // This preserves existing data on server restart
        var created = dbContext.Database.EnsureCreated();
        
        // Only seed default data if database was just created
        if (created)
        {
            SeedDefaultData(dbContext);
        }
    }

    private static void SeedDefaultData(AppDbContext dbContext)
    {
        // Seed default data only if not already present
        if (!dbContext.Roles.Any())
        {
            dbContext.Roles.AddRange(
                new Role { Id = 1, Name = "Admin", IsActive = true },
                new Role { Id = 2, Name = "Cashier", IsActive = true },
                new Role { Id = 3, Name = "Manager", IsActive = true });
            dbContext.SaveChanges();
        }

        if (!dbContext.Users.Any())
        {
            dbContext.Users.AddRange(
                new User { Id = 1, Username = "admin", Password = "admin123", RoleId = 1, IsActive = true },
                new User { Id = 2, Username = "cashier", Password = "cashier123", RoleId = 2, IsActive = true },
                new User { Id = 3, Username = "manager", Password = "manager123", RoleId = 3, IsActive = true });
            dbContext.SaveChanges();
        }

        if (!dbContext.Products.Any())
        {
            dbContext.Products.AddRange(
                new Product { Id = 1, Name = "Paracetamol 500mg", Category = "Pain Relief", Barcode = "MED-0001", UnitPrice = 80m, StockQuantity = 50, ExpiryDate = new DateTime(2027, 6, 30) },
                new Product { Id = 2, Name = "Amoxicillin 250mg", Category = "Antibiotic", Barcode = "MED-0002", UnitPrice = 240m, StockQuantity = 40, ExpiryDate = new DateTime(2026, 12, 31) },
                new Product { Id = 3, Name = "Vitamin C", Category = "Supplements", Barcode = "MED-0003", UnitPrice = 150m, StockQuantity = 75, ExpiryDate = new DateTime(2028, 3, 31) });
            dbContext.SaveChanges();
        }
    }
}
