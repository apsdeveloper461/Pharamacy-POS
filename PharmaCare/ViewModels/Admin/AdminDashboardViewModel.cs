using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using PharmaCare.Data;
using PharmaCare.Helpers;
using PharmaCare.Models;
using PharmaCare.Services;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;

namespace PharmaCare.ViewModels.Admin;

/// <summary>
/// ViewModel for the admin system dashboard.
/// Provides system overview, role management, audit logs, and exports.
/// </summary>
public partial class AdminDashboardViewModel : BaseViewModel
{
    private readonly AppDbContext _context;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private int totalUsers;

    [ObservableProperty]
    private int totalProducts;

    [ObservableProperty]
    private int totalOrders;

    [ObservableProperty]
    private decimal totalRevenue;

    [ObservableProperty]
    private string systemHealth = "Unknown";

    [ObservableProperty]
    private string databasePath = Path.Combine(AppContext.BaseDirectory, "pharmacare.db");

    [ObservableProperty]
    private string exportFolder = Path.Combine(AppContext.BaseDirectory, "Exports");

    [ObservableProperty]
    private string lastUpdated = "Not loaded yet";

    [ObservableProperty]
    private ObservableCollection<User> users = new();

    [ObservableProperty]
    private ObservableCollection<string> auditLogs = new();

    [ObservableProperty]
    private ObservableCollection<string> roles = new(["Admin", "Cashier", "Manager"]);

    [ObservableProperty]
    private User? selectedUser;

    [ObservableProperty]
    private string selectedRole = "Manager";

    [ObservableProperty]
    private int lowStockCount;

    [ObservableProperty]
    private int expiringCount;

    public AdminDashboardViewModel()
    {
        _context = new AppDbContext();
        _ = LoadDashboardAsync();
    }

    partial void OnSelectedUserChanged(User? value)
    {
        if (value != null && Roles.Contains(value.Role))
        {
            SelectedRole = value.Role;
        }
    }

    [RelayCommand]
    public async Task LoadDashboardAsync()
    {
        try
        {
            IsLoading = true;

            var userList = await _context.Users
                .OrderBy(u => u.FullName)
                .ToListAsync();

            var productList = await _context.Products
                .Where(p => p.IsActive)
                .OrderBy(p => p.Name)
                .ToListAsync();

            var orders = await _context.Orders
                .Where(o => o.Status == "Completed")
                .ToListAsync();

            var lowStock = productList.Count(p => p.Stock <= 10);
            var expiring = productList.Count(p => p.ExpiryDate <= DateTime.Now.AddDays(30));
            var revenue = orders.Sum(o => o.FinalAmount);

            Users = new ObservableCollection<User>(userList);
            TotalUsers = userList.Count;
            TotalProducts = productList.Count;
            TotalOrders = orders.Count;
            TotalRevenue = revenue;
            LowStockCount = lowStock;
            ExpiringCount = expiring;
            SystemHealth = (lowStock == 0 && expiring == 0) ? "Healthy" : "Attention Needed";
            LastUpdated = DateTime.Now.ToString("MMM dd, yyyy hh:mm tt");

            if (AuditLogs.Count == 0)
            {
                AuditLogs.Add($"Dashboard loaded at {LastUpdated}");
                AuditLogs.Add($"Active users: {TotalUsers}, products: {TotalProducts}, orders: {TotalOrders}");
            }
        }
        catch (Exception ex)
        {
            NotificationService.ShowError("Admin Dashboard Error", $"Unable to load admin dashboard: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public async Task UpdateSelectedUserRoleAsync()
    {
        if (SelectedUser == null)
        {
            NotificationService.ShowWarning("Update Role", "Please select a user first.");
            return;
        }

        if (!Roles.Contains(SelectedRole))
        {
            NotificationService.ShowWarning("Update Role", "Please choose a valid role.");
            return;
        }

        try
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == SelectedUser.Id);
            if (user == null)
            {
                NotificationService.ShowError("Update Role", "User not found.");
                return;
            }

            user.Role = SelectedRole;
            await _context.SaveChangesAsync();

            AuditLogs.Insert(0, $"{user.FullName} role changed to {SelectedRole} at {DateTime.Now:hh:mm tt}.");
            await LoadDashboardAsync();
            NotificationService.ShowSuccess("Role Updated", $"{user.FullName} is now a {SelectedRole}.");
        }
        catch (Exception ex)
        {
            NotificationService.ShowError("Update Role", $"Unable to update role: {ex.Message}");
        }
    }

    [RelayCommand]
    public async Task ExportAllDataAsync()
    {
        try
        {
            IsLoading = true;

            if (!Directory.Exists(ExportFolder))
                Directory.CreateDirectory(ExportFolder);

            var users = await _context.Users.OrderBy(u => u.FullName).ToListAsync();
            var products = await _context.Products.OrderBy(p => p.Name).ToListAsync();
            var orders = await _context.Orders.OrderByDescending(o => o.CreatedAt).ToListAsync();

            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var jsonPath = Path.Combine(ExportFolder, $"pharmacare_export_{timestamp}.json");
            var csvUsersPath = Path.Combine(ExportFolder, $"users_{timestamp}.csv");
            var csvProductsPath = Path.Combine(ExportFolder, $"products_{timestamp}.csv");
            var csvOrdersPath = Path.Combine(ExportFolder, $"orders_{timestamp}.csv");

            var jsonPayload = new
            {
                Users = users.Select(u => new { u.Id, u.FullName, u.Email, u.Role, u.IsActive, u.CreatedAt }).ToList(),
                Products = products.Select(p => new { p.Id, p.Name, p.Category, p.Manufacturer, p.Barcode, p.Price, p.Stock, p.ExpiryDate, p.IsActive }).ToList(),
                Orders = orders.Select(o => new { o.Id, o.CustomerId, o.CashierId, o.TotalAmount, o.Discount, o.FinalAmount, o.Status, o.CreatedAt }).ToList()
            };

            await File.WriteAllTextAsync(jsonPath, JsonSerializer.Serialize(jsonPayload, new JsonSerializerOptions
            {
                WriteIndented = true
            }));

            var userCsv = new StringBuilder();
            userCsv.AppendLine("Id,FullName,Email,Role,IsActive,CreatedAt");
            foreach (var user in users)
            {
                userCsv.AppendLine($"{user.Id},\"{user.FullName}\",\"{user.Email}\",{user.Role},{user.IsActive},{user.CreatedAt:O}");
            }
            await File.WriteAllTextAsync(csvUsersPath, userCsv.ToString());

            var productCsv = new StringBuilder();
            productCsv.AppendLine("Id,Name,Category,Manufacturer,Barcode,Price,Stock,ExpiryDate,IsActive");
            foreach (var product in products)
            {
                productCsv.AppendLine($"{product.Id},\"{product.Name}\",\"{product.Category}\",\"{product.Manufacturer}\",\"{product.Barcode}\",{product.Price.ToString(CultureInfo.InvariantCulture)},{product.Stock},{product.ExpiryDate:O},{product.IsActive}");
            }
            await File.WriteAllTextAsync(csvProductsPath, productCsv.ToString());

            var orderCsv = new StringBuilder();
            orderCsv.AppendLine("Id,CustomerId,CashierId,TotalAmount,Discount,FinalAmount,Status,CreatedAt");
            foreach (var order in orders)
            {
                orderCsv.AppendLine($"{order.Id},{order.CustomerId},{order.CashierId},{order.TotalAmount.ToString(CultureInfo.InvariantCulture)},{order.Discount.ToString(CultureInfo.InvariantCulture)},{order.FinalAmount.ToString(CultureInfo.InvariantCulture)},\"{order.Status}\",{order.CreatedAt:O}");
            }
            await File.WriteAllTextAsync(csvOrdersPath, orderCsv.ToString());

            AuditLogs.Insert(0, $"Data exported at {DateTime.Now:hh:mm tt}.");
            NotificationService.ShowSuccess("Export Complete", $"Data exported to {ExportFolder}");
        }
        catch (Exception ex)
        {
            NotificationService.ShowError("Export Error", $"Unable to export data: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }
}
