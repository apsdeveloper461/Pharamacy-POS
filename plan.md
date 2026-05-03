# 💊 PharmaCare — WPF C# Project Full Implementation Plan
> EAD Project | SQLite + Entity Framework Core | MVVM | 3 Roles | Modern UI

---

## 📌 Project Overview

| Property | Detail |
|---|---|
| **App Type** | WPF Desktop Application (.NET 10) |
| **Architecture** | MVVM (CommunityToolkit.Mvvm) |
| **Database** | SQLite via Entity Framework Core |
| **Roles** | Admin · Cashier · Manager |
| **Shop Type** | Pharmacy |
| **Novelty 1** | QR Code per Product (auto-generated) |
| **Novelty 2** | CSV Bulk Upload with Preview & Validation |
| **UI Style** | Modern sidebar dashboard, shared Theme.xaml |
| **PDF** | Bills + Reports via QuestPDF |

---

## 🗂️ Full Project Structure

```
PharmaCare/
├── Models/
│   ├── User.cs
│   ├── Product.cs
│   ├── Order.cs
│   ├── OrderItem.cs
│   └── StockHistory.cs
├── Data/
│   ├── AppDbContext.cs
│   └── Migrations/
├── Repositories/
│   ├── IRepository.cs           ← Generic interface (DRY)
│   ├── BaseRepository.cs        ← Generic EF implementation
│   ├── UserRepository.cs
│   ├── ProductRepository.cs
│   └── OrderRepository.cs
├── Services/
│   ├── AuthService.cs
│   ├── ProductService.cs
│   ├── OrderService.cs
│   ├── ReportService.cs
│   ├── QRCodeService.cs         ← Novelty 1
│   └── CsvImportService.cs      ← Novelty 2
├── ViewModels/
│   ├── BaseViewModel.cs         ← INotifyPropertyChanged (DRY)
│   ├── Auth/LoginViewModel.cs
│   ├── Admin/
│   │   ├── DashboardViewModel.cs
│   │   ├── ProductManagementViewModel.cs
│   │   ├── CsvPreviewViewModel.cs
│   │   ├── UserManagementViewModel.cs
│   │   └── ReportsViewModel.cs
│   ├── Cashier/
│   │   ├── POSViewModel.cs
│   │   └── BillingViewModel.cs
│   └── Manager/
│       ├── DashboardViewModel.cs
│       ├── InventoryViewModel.cs
│       ├── OrdersViewModel.cs
│       └── ReportsViewModel.cs
├── Views/
│   ├── Auth/LoginView.xaml
│   ├── Shell/
│   │   ├── MainShell.xaml       ← Sidebar + TopBar + ContentArea
│   │   └── SidebarControl.xaml
│   ├── Admin/
│   │   ├── DashboardView.xaml
│   │   ├── ProductManagementView.xaml
│   │   ├── CsvPreviewView.xaml
│   │   ├── UserManagementView.xaml
│   │   └── ReportsView.xaml
│   ├── Cashier/
│   │   ├── POSView.xaml
│   │   └── BillingView.xaml
│   └── Manager/
│       ├── DashboardView.xaml
│       ├── InventoryView.xaml
│       ├── OrdersView.xaml
│       └── ReportsView.xaml
├── Helpers/
│   ├── ValidationHelper.cs      ← All validation (DRY)
│   ├── NotificationService.cs   ← All toast/messages (DRY)
│   ├── SessionManager.cs
│   ├── PasswordHasher.cs
│   ├── PdfGenerator.cs
│   ├── QRCodeGenerator.cs
│   └── CsvParser.cs
├── Resources/
│   ├── Theme.xaml               ← ALL colors, fonts, styles
│   ├── Icons/
│   └── Images/
└── App.xaml                     ← Merges Theme.xaml globally
```

---

## 🎨 WPF Layout Panels — When to Use What

### ✅ Grid — Main page layout, form layouts
Use when you need **precise row/column positioning** with defined sizes.
```xml
<!-- Page layout: sidebar + content -->
<Grid>
    <Grid.ColumnDefinitions>
        <ColumnDefinition Width="220"/>         <!-- Sidebar fixed -->
        <ColumnDefinition Width="*"/>           <!-- Content fills rest -->
    </Grid.ColumnDefinitions>
    <SidebarControl Grid.Column="0"/>
    <ContentControl Grid.Column="1" Content="{Binding CurrentView}"/>
</Grid>

<!-- Form layout: label + input pairs -->
<Grid>
    <Grid.ColumnDefinitions>
        <ColumnDefinition Width="150"/>
        <ColumnDefinition Width="*"/>
    </Grid.ColumnDefinitions>
    <Grid.RowDefinitions>
        <RowDefinition Height="Auto"/>
        <RowDefinition Height="Auto"/>
        <RowDefinition Height="Auto"/>
    </Grid.RowDefinitions>
    <TextBlock Grid.Row="0" Grid.Column="0" Text="Product Name"/>
    <TextBox    Grid.Row="0" Grid.Column="1" Text="{Binding Name}"/>
    <TextBlock Grid.Row="1" Grid.Column="0" Text="Price"/>
    <TextBox    Grid.Row="1" Grid.Column="1" Text="{Binding Price}"/>
</Grid>
```

---

### ✅ DataGrid / ListView — Product tables, order lists
Use for **tabular data with rows and columns**.
```xml
<!-- Product management table -->
<DataGrid ItemsSource="{Binding Products}"
          AutoGenerateColumns="False"
          CanUserAddRows="False"
          Style="{StaticResource ModernDataGrid}">
    <DataGrid.Columns>
        <DataGridTextColumn Header="Name"     Binding="{Binding Name}"     Width="*"/>
        <DataGridTextColumn Header="Category" Binding="{Binding Category}" Width="120"/>
        <DataGridTextColumn Header="Price"    Binding="{Binding Price}"    Width="80"/>
        <DataGridTextColumn Header="Stock"    Binding="{Binding Stock}"    Width="80"/>
        <DataGridTemplateColumn Header="QR"   Width="60">
            <DataGridTemplateColumn.CellTemplate>
                <DataTemplate>
                    <Image Source="{Binding QRCodeImage}" Width="40" Height="40"/>
                </DataTemplate>
            </DataGridTemplateColumn.CellTemplate>
        </DataGridTemplateColumn>
        <DataGridTemplateColumn Header="Actions" Width="120">
            <DataGridTemplateColumn.CellTemplate>
                <DataTemplate>
                    <StackPanel Orientation="Horizontal">
                        <Button Content="Edit"   Command="{Binding DataContext.EditCommand, RelativeSource={RelativeSource AncestorType=DataGrid}}" CommandParameter="{Binding}"/>
                        <Button Content="Delete" Command="{Binding DataContext.DeleteCommand, RelativeSource={RelativeSource AncestorType=DataGrid}}" CommandParameter="{Binding}"/>
                    </StackPanel>
                </DataTemplate>
            </DataGridTemplateColumn.CellTemplate>
        </DataGridTemplateColumn>
    </DataGrid.Columns>
</DataGrid>
```

---

### ✅ WrapPanel — Product cards grid (Browse view)
Use when items should **wrap to next line** when space runs out. Perfect for product cards.
```xml
<!-- Customer browse: product cards wrap responsively -->
<ScrollViewer>
    <WrapPanel Orientation="Horizontal" ItemWidth="200" ItemHeight="240">
        <ItemsControl ItemsSource="{Binding Products}">
            <ItemsControl.ItemsPanel>
                <ItemsPanelTemplate>
                    <WrapPanel Orientation="Horizontal"/>
                </ItemsPanelTemplate>
            </ItemsControl.ItemsPanel>
            <ItemsControl.ItemTemplate>
                <DataTemplate>
                    <Border Style="{StaticResource ProductCard}" Width="190" Margin="5">
                        <StackPanel>
                            <Image Source="{Binding ImagePath}" Height="100"/>
                            <TextBlock Text="{Binding Name}" Style="{StaticResource CardTitle}"/>
                            <TextBlock Text="{Binding Price, StringFormat='Rs. {0:N0}'}" Style="{StaticResource PriceText}"/>
                            <Button Content="Add to Cart" Command="{Binding DataContext.AddToCartCommand, RelativeSource={RelativeSource AncestorType=ItemsControl}}" CommandParameter="{Binding}"/>
                        </StackPanel>
                    </Border>
                </DataTemplate>
            </ItemsControl.ItemTemplate>
        </ItemsControl>
    </WrapPanel>
</ScrollViewer>
```

---

### ✅ StackPanel — Sidebar, form buttons, vertical lists
Use for **linear stacking** of elements in one direction.
```xml
<!-- Sidebar navigation -->
<StackPanel Orientation="Vertical">
    <Button Content="🏠  Dashboard"  Command="{Binding NavCommand}" CommandParameter="Dashboard" Style="{StaticResource SidebarItem}"/>
    <Button Content="💊  Products"   Command="{Binding NavCommand}" CommandParameter="Products"  Style="{StaticResource SidebarItem}"/>
    <Button Content="🛒  Orders"     Command="{Binding NavCommand}" CommandParameter="Orders"    Style="{StaticResource SidebarItem}"/>
    <Button Content="📊  Reports"    Command="{Binding NavCommand}" CommandParameter="Reports"   Style="{StaticResource SidebarItem}" Visibility="{Binding IsAdmin}"/>
    <Button Content="👥  Users"      Command="{Binding NavCommand}" CommandParameter="Users"     Style="{StaticResource SidebarItem}" Visibility="{Binding IsAdmin}"/>
</StackPanel>

<!-- Form action buttons -->
<StackPanel Orientation="Horizontal" HorizontalAlignment="Right">
    <Button Content="Cancel" Style="{StaticResource SecondaryButton}" Command="{Binding CancelCommand}"/>
    <Button Content="Save"   Style="{StaticResource PrimaryButton}"   Command="{Binding SaveCommand}"/>
</StackPanel>
```

---

### ✅ UniformGrid — Dashboard stat cards
Use when all items should be **same size in a grid**.
```xml
<!-- Admin dashboard: 4 equal stat cards -->
<UniformGrid Rows="1" Columns="4" Margin="0,0,0,24">
    <Border Style="{StaticResource StatCard}">
        <StackPanel>
            <TextBlock Text="Total Sales" Style="{StaticResource StatLabel}"/>
            <TextBlock Text="{Binding TotalSales, StringFormat='Rs. {0:N0}'}" Style="{StaticResource StatValue}"/>
            <TextBlock Text="↑ 12% this week" Style="{StaticResource StatTrend}"/>
        </StackPanel>
    </Border>
    <Border Style="{StaticResource StatCard}">
        <StackPanel>
            <TextBlock Text="Orders Today" Style="{StaticResource StatLabel}"/>
            <TextBlock Text="{Binding OrdersToday}" Style="{StaticResource StatValue}"/>
        </StackPanel>
    </Border>
    <Border Style="{StaticResource StatCard}">
        <StackPanel>
            <TextBlock Text="Products" Style="{StaticResource StatLabel}"/>
            <TextBlock Text="{Binding TotalProducts}" Style="{StaticResource StatValue}"/>
        </StackPanel>
    </Border>
    <Border Style="{StaticResource StatCard}">
        <StackPanel>
            <TextBlock Text="Low Stock" Style="{StaticResource StatLabel}"/>
            <TextBlock Text="{Binding LowStockCount}" Style="{StaticResource StatValue}" Foreground="{StaticResource DangerBrush}"/>
        </StackPanel>
    </Border>
</UniformGrid>
```

---

### ✅ DockPanel — TopBar layout
Use to **dock items to edges**, letting the center fill remaining space.
```xml
<!-- Top bar: logo left, user info right, title center -->
<DockPanel LastChildFill="True" Background="{StaticResource TopBarBrush}" Height="60">
    <StackPanel DockPanel.Dock="Left" Orientation="Horizontal" VerticalAlignment="Center" Margin="16,0">
        <Image Source="/Resources/Icons/logo.png" Height="32"/>
        <TextBlock Text="PharmaCare" Style="{StaticResource LogoText}" Margin="8,0,0,0"/>
    </StackPanel>
    <StackPanel DockPanel.Dock="Right" Orientation="Horizontal" VerticalAlignment="Center" Margin="16,0">
        <TextBlock Text="{Binding UserName}" Style="{StaticResource UserNameText}"/>
        <Button Content="Logout" Style="{StaticResource LogoutButton}" Command="{Binding LogoutCommand}"/>
    </StackPanel>
    <TextBlock Text="{Binding PageTitle}" Style="{StaticResource PageTitleText}" VerticalAlignment="Center" HorizontalAlignment="Center"/>
</DockPanel>
```

---

### ✅ ScrollViewer — Any content that may overflow
Wrap long lists, forms, or WrapPanels in ScrollViewer.
```xml
<ScrollViewer VerticalScrollBarVisibility="Auto" HorizontalScrollBarVisibility="Disabled">
    <StackPanel>
        <!-- Long content here -->
    </StackPanel>
</ScrollViewer>
```

---

### ✅ Responsive Design Strategy in WPF

WPF doesn't have media queries, but use these patterns:

```xml
<!-- Use * (star sizing) for proportional columns -->
<Grid.ColumnDefinitions>
    <ColumnDefinition Width="2*"/>   <!-- 2/3 of space -->
    <ColumnDefinition Width="1*"/>   <!-- 1/3 of space -->
</Grid.ColumnDefinitions>

<!-- ViewBox scales content to fit any size -->
<Viewbox Stretch="Uniform">
    <StackPanel Width="1200">
        <!-- Fixed-width content scales proportionally -->
    </StackPanel>
</Viewbox>

<!-- MinWidth/MaxWidth for sane limits -->
<Border MinWidth="300" MaxWidth="600" HorizontalAlignment="Stretch">
    <!-- Form that doesn't stretch too wide on large screens -->
</Border>
```

---

## 🎨 Theme.xaml — Complete Shared Variables

```xml
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    xmlns:sys="clr-namespace:System;assembly=mscorlib">

    <!-- ══ COLORS ══ -->
    <Color x:Key="PrimaryColor">#2563EB</Color>
    <Color x:Key="PrimaryDarkColor">#1D4ED8</Color>
    <Color x:Key="PrimaryLightColor">#DBEAFE</Color>
    <Color x:Key="AccentColor">#10B981</Color>
    <Color x:Key="DangerColor">#EF4444</Color>
    <Color x:Key="WarningColor">#F59E0B</Color>
    <Color x:Key="InfoColor">#06B6D4</Color>
    <Color x:Key="SidebarColor">#1E293B</Color>
    <Color x:Key="SidebarActiveColor">#2563EB</Color>
    <Color x:Key="BackgroundColor">#F1F5F9</Color>
    <Color x:Key="CardColor">#FFFFFF</Color>
    <Color x:Key="TopBarColor">#FFFFFF</Color>
    <Color x:Key="TextPrimaryColor">#0F172A</Color>
    <Color x:Key="TextMutedColor">#64748B</Color>
    <Color x:Key="BorderColor">#E2E8F0</Color>

    <!-- ══ BRUSHES ══ -->
    <SolidColorBrush x:Key="PrimaryBrush"       Color="{StaticResource PrimaryColor}"/>
    <SolidColorBrush x:Key="PrimaryDarkBrush"   Color="{StaticResource PrimaryDarkColor}"/>
    <SolidColorBrush x:Key="PrimaryLightBrush"  Color="{StaticResource PrimaryLightColor}"/>
    <SolidColorBrush x:Key="AccentBrush"        Color="{StaticResource AccentColor}"/>
    <SolidColorBrush x:Key="DangerBrush"        Color="{StaticResource DangerColor}"/>
    <SolidColorBrush x:Key="WarningBrush"       Color="{StaticResource WarningColor}"/>
    <SolidColorBrush x:Key="SidebarBrush"       Color="{StaticResource SidebarColor}"/>
    <SolidColorBrush x:Key="BackgroundBrush"    Color="{StaticResource BackgroundColor}"/>
    <SolidColorBrush x:Key="CardBrush"          Color="{StaticResource CardColor}"/>
    <SolidColorBrush x:Key="TextPrimaryBrush"   Color="{StaticResource TextPrimaryColor}"/>
    <SolidColorBrush x:Key="TextMutedBrush"     Color="{StaticResource TextMutedColor}"/>
    <SolidColorBrush x:Key="BorderBrush"        Color="{StaticResource BorderColor}"/>

    <!-- ══ TYPOGRAPHY ══ -->
    <sys:Double x:Key="FontSizeXs">11</sys:Double>
    <sys:Double x:Key="FontSizeSm">13</sys:Double>
    <sys:Double x:Key="FontSizeBase">14</sys:Double>
    <sys:Double x:Key="FontSizeLg">16</sys:Double>
    <sys:Double x:Key="FontSizeXl">20</sys:Double>
    <sys:Double x:Key="FontSize2xl">24</sys:Double>
    <sys:Double x:Key="FontSize3xl">30</sys:Double>
    <FontFamily x:Key="AppFont">Segoe UI</FontFamily>

    <!-- ══ SPACING ══ -->
    <sys:Double x:Key="SpacingSm">8</sys:Double>
    <sys:Double x:Key="SpacingMd">16</sys:Double>
    <sys:Double x:Key="SpacingLg">24</sys:Double>
    <sys:Double x:Key="SpacingXl">32</sys:Double>
    <sys:Double x:Key="BorderRadius">8</sys:Double>
    <sys:Double x:Key="BorderRadiusLg">12</sys:Double>
    <sys:Double x:Key="SidebarWidth">220</sys:Double>
    <sys:Double x:Key="TopBarHeight">64</sys:Double>

    <!-- ══ REUSABLE STYLES ══ -->

    <!-- Buttons -->
    <Style x:Key="PrimaryButton" TargetType="Button">
        <Setter Property="Background"   Value="{StaticResource PrimaryBrush}"/>
        <Setter Property="Foreground"   Value="White"/>
        <Setter Property="FontSize"     Value="{StaticResource FontSizeBase}"/>
        <Setter Property="FontWeight"   Value="SemiBold"/>
        <Setter Property="Padding"      Value="20,10"/>
        <Setter Property="BorderThickness" Value="0"/>
        <Setter Property="Cursor"       Value="Hand"/>
        <Setter Property="Template">
            <Setter.Value>
                <ControlTemplate TargetType="Button">
                    <Border Background="{TemplateBinding Background}" CornerRadius="6" Padding="{TemplateBinding Padding}">
                        <ContentPresenter HorizontalAlignment="Center" VerticalAlignment="Center"/>
                    </Border>
                    <ControlTemplate.Triggers>
                        <Trigger Property="IsMouseOver" Value="True">
                            <Setter Property="Background" Value="{StaticResource PrimaryDarkBrush}"/>
                        </Trigger>
                        <Trigger Property="IsEnabled" Value="False">
                            <Setter Property="Opacity" Value="0.5"/>
                        </Trigger>
                    </ControlTemplate.Triggers>
                </ControlTemplate>
            </Setter.Value>
        </Setter>
    </Style>

    <Style x:Key="DangerButton"    TargetType="Button" BasedOn="{StaticResource PrimaryButton}">
        <Setter Property="Background" Value="{StaticResource DangerBrush}"/>
    </Style>
    <Style x:Key="SecondaryButton" TargetType="Button" BasedOn="{StaticResource PrimaryButton}">
        <Setter Property="Background"  Value="Transparent"/>
        <Setter Property="Foreground"  Value="{StaticResource PrimaryBrush}"/>
        <Setter Property="BorderBrush" Value="{StaticResource PrimaryBrush}"/>
        <Setter Property="BorderThickness" Value="1"/>
    </Style>

    <!-- Card -->
    <Style x:Key="Card" TargetType="Border">
        <Setter Property="Background"       Value="{StaticResource CardBrush}"/>
        <Setter Property="CornerRadius"     Value="10"/>
        <Setter Property="Padding"          Value="20"/>
        <Setter Property="Margin"           Value="8"/>
        <Setter Property="Effect">
            <Setter.Value>
                <DropShadowEffect ShadowDepth="2" BlurRadius="8" Opacity="0.08" Color="#000000"/>
            </Setter.Value>
        </Setter>
    </Style>

    <!-- Input field -->
    <Style x:Key="InputField" TargetType="TextBox">
        <Setter Property="FontSize"          Value="{StaticResource FontSizeBase}"/>
        <Setter Property="Padding"           Value="10,8"/>
        <Setter Property="BorderBrush"       Value="{StaticResource BorderBrush}"/>
        <Setter Property="BorderThickness"   Value="1"/>
        <Setter Property="Background"        Value="White"/>
        <Setter Property="Foreground"        Value="{StaticResource TextPrimaryBrush}"/>
    </Style>

    <!-- Form label -->
    <Style x:Key="FormLabel" TargetType="TextBlock">
        <Setter Property="FontSize"   Value="{StaticResource FontSizeSm}"/>
        <Setter Property="FontWeight" Value="SemiBold"/>
        <Setter Property="Foreground" Value="{StaticResource TextMutedBrush}"/>
        <Setter Property="Margin"     Value="0,0,0,4"/>
    </Style>

    <!-- Page heading -->
    <Style x:Key="PageHeading" TargetType="TextBlock">
        <Setter Property="FontSize"   Value="{StaticResource FontSize2xl}"/>
        <Setter Property="FontWeight" Value="Bold"/>
        <Setter Property="Foreground" Value="{StaticResource TextPrimaryBrush}"/>
        <Setter Property="Margin"     Value="0,0,0,20"/>
    </Style>

    <!-- Sidebar nav item -->
    <Style x:Key="SidebarItem" TargetType="Button">
        <Setter Property="Background"       Value="Transparent"/>
        <Setter Property="Foreground"       Value="#94A3B8"/>
        <Setter Property="FontSize"         Value="{StaticResource FontSizeBase}"/>
        <Setter Property="Padding"          Value="16,12"/>
        <Setter Property="HorizontalContentAlignment" Value="Left"/>
        <Setter Property="BorderThickness"  Value="0"/>
        <Setter Property="Cursor"           Value="Hand"/>
        <Style.Triggers>
            <Trigger Property="IsMouseOver" Value="True">
                <Setter Property="Background" Value="#334155"/>
                <Setter Property="Foreground" Value="White"/>
            </Trigger>
        </Style.Triggers>
    </Style>

    <!-- Sidebar active item -->
    <Style x:Key="SidebarItemActive" TargetType="Button" BasedOn="{StaticResource SidebarItem}">
        <Setter Property="Background" Value="{StaticResource PrimaryBrush}"/>
        <Setter Property="Foreground" Value="White"/>
    </Style>

    <!-- Validation error text -->
    <Style x:Key="ValidationError" TargetType="TextBlock">
        <Setter Property="FontSize"   Value="{StaticResource FontSizeXs}"/>
        <Setter Property="Foreground" Value="{StaticResource DangerBrush}"/>
        <Setter Property="Margin"     Value="0,2,0,0"/>
    </Style>

</ResourceDictionary>
```

---

## 🗄️ Database Models

### User.cs
```csharp
public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "Customer"; // Admin | Cashier | Customer
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
```

### Product.cs
```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string Manufacturer { get; set; } = "";
    public string Barcode { get; set; } = "";        // unique
    public string? ImagePath { get; set; }
    public string? QRCodePath { get; set; }          // auto-generated
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<StockHistory> StockHistories { get; set; } = new List<StockHistory>();
}
```

### Order.cs
```csharp
public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int? CashierId { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal Discount { get; set; }
    public decimal FinalAmount { get; set; }
    public string Status { get; set; } = "Pending"; // Pending | Completed | Cancelled
    public string? BillPdfPath { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public User Customer { get; set; } = null!;
    public User? Cashier { get; set; }
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
```

### OrderItem.cs
```csharp
public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
```

### StockHistory.cs
```csharp
public class StockHistory
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int ChangeAmount { get; set; }    // negative = deduction
    public string Reason { get; set; } = ""; // Order | Restock | Manual | CSV Import
    public int ChangedBy { get; set; }       // UserId
    public DateTime ChangedAt { get; set; } = DateTime.Now;
    public Product Product { get; set; } = null!;
}
```

---

## 📦 NuGet Packages

```xml
<!-- .csproj -->
<PackageReference Include="Microsoft.EntityFrameworkCore"            Version="8.0.*"/>
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite"     Version="8.0.*"/>
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools"      Version="8.0.*"/>
<PackageReference Include="BCrypt.Net-Next"                          Version="4.0.*"/>
<PackageReference Include="QuestPDF"                                 Version="2024.*"/>
<PackageReference Include="QRCoder"                                  Version="1.4.*"/>
<PackageReference Include="CsvHelper"                                Version="33.*"/>
<PackageReference Include="CommunityToolkit.Mvvm"                    Version="8.3.*"/>
```

---

## 🔐 Roles & Permissions Matrix

| Feature | Admin | Cashier | Manager |
|---|:---:|:---:|:---:|
| Login / Logout | ✅ | ✅ | ✅ |
| Browse Products | ✅ | ✅ | ✅ |
| Search Products | ✅ | ✅ | ✅ |
| View Product QR | ✅ | ✅ | ✅ |
| Place Order | ❌ | ✅ | ✅ |
| Generate Bill PDF | ❌ | ✅ | ✅ |
| View Own Orders | ❌ | ✅ | ✅ |
| View All Orders | ✅ | ❌ | ✅ |
| Product CRUD | ✅ | ❌ | ❌ |
| CSV Bulk Import | ✅ | ❌ | ❌ |
| Manage Users | ✅ | ❌ | ❌ |
| Sales Reports | ✅ | ❌ | ✅ |
| Low Stock Alerts | ✅ | ✅ | ✅ |
| Inventory Management | ✅ | ❌ | ✅ |
| Reorder Management | ✅ | ❌ | ✅ |

---

## 🚀 Step-by-Step Implementation Phases

---

### PHASE 1 — Project Setup & Foundation
**Goal:** Skeleton compiles, DB connects, seed data loads.

- [ ] Create WPF project targeting .NET 8
- [ ] Install all NuGet packages
- [ ] Create `Resources/Theme.xaml` with all color/style variables
- [ ] Merge Theme.xaml in `App.xaml`
- [ ] Create all Model classes
- [ ] Create `AppDbContext.cs` with DbSets and relationships
- [ ] Configure SQLite connection string in `App.xaml.cs`
- [ ] Run `dotnet ef migrations add InitialCreate`
- [ ] Run `dotnet ef database update`
- [ ] Create `DataSeeder.cs` — seed 1 Admin, 1 Cashier, 1 Customer, 10 Products
- [ ] Call seeder on app startup

**Deliverable:** App starts, DB created with seed data.

---

### PHASE 2 — Shell UI (Sidebar + TopBar)
**Goal:** Main window with sidebar navigation working, role-based menu items (Admin/Cashier/Manager).

- [ ] Create `MainShell.xaml` using Grid (2 columns: sidebar + content)
- [ ] Create `SidebarControl.xaml` using StackPanel for nav items
- [ ] Apply `SidebarItem` / `SidebarItemActive` styles from Theme.xaml
- [ ] Create `TopBar` using DockPanel (logo left, user right, title center)
- [ ] Create `SessionManager.cs` static class
- [ ] Implement role-based Visibility bindings on sidebar items
  - Admin: sees Dashboard, Products, CSV Import, Reports, Users
  - Cashier: sees Products, Orders, Low Stock Alerts
  - Manager: sees Dashboard, Inventory, Orders, Reports
- [ ] Set up ContentControl for dynamic page loading (navigate between views)
- [ ] Create `MainShellViewModel.cs` with NavCommand

**Layout used:** Grid (shell), StackPanel (sidebar items), DockPanel (topbar)
**Deliverable:** Shell renders with sidebar. Clicking nav items switches content area. Menus change by role.

---

### PHASE 3 — Authentication
**Goal:** Login works, wrong credentials show error, session set, routed by role (Admin/Cashier/Manager).

- [ ] Create `LoginView.xaml` — centered card with Grid form layout
- [ ] Create `LoginViewModel.cs` with Email, Password, LoginCommand
- [ ] Implement `ValidationHelper.IsEmpty()`, `IsValidEmail()`
- [ ] Show inline error TextBlocks under each field using `ValidationError` style
- [ ] Implement `AuthService.Login(email, password)` using BCrypt verify
- [ ] On success: set `SessionManager.CurrentUser`, navigate to correct dashboard based on role
- [ ] Implement Logout: clear session, navigate back to LoginView
- [ ] Disable Login button when fields are empty (CanExecute)

**Validation rules:**
- Email: not empty, valid format
- Password: not empty, min 6 chars
- Wrong credentials: "Invalid email or password"
- Inactive account: "Your account has been deactivated"

**Deliverable:** Login/logout fully working with validation and role-based routing.

---

### PHASE 4 — Product Management (Admin)
**Goal:** Admin can Add, Edit, Delete, Search products. QR generated on save.

- [ ] Create `ProductManagementView.xaml`:
  - Top: Search bar (StackPanel horizontal) + Add button
  - Main: DataGrid with all product columns + QR image column + Actions
- [ ] Create `ProductManagementViewModel.cs`
- [ ] Implement `ProductRepository` with CRUD methods
- [ ] Implement Add/Edit dialog (separate `ProductFormView.xaml`)
  - Use Grid for 2-column form layout (label + input)
  - Validate all fields inline
- [ ] Implement `QRCodeService.GenerateQR(product)`:
  - Build JSON payload from product
  - Use QRCoder to generate bitmap
  - Save as PNG to `/QRCodes/product_{id}.png`
  - Store path in `Product.QRCodePath`
- [ ] Call QR generation on every product save (create + edit)
- [ ] Show QR preview in product form
- [ ] Implement search: filter by Name, Category, Barcode
- [ ] Implement soft delete (set IsActive = false)
- [ ] Low stock highlight: rows with Stock < 10 shown in orange

**Validation rules:**
- Name: required
- Price: required, > 0
- Stock: required, >= 0
- ExpiryDate: required, must be future date
- Barcode: required, must be unique (check DB, show "Barcode already in use")
- Category: required

**Deliverable:** Full product CRUD with auto QR. DataGrid shows QR image.

---

### PHASE 5 — CSV Bulk Upload (Admin Novelty)
**Goal:** Admin uploads CSV, sees preview, edits/removes rows, imports valid ones.

- [ ] Add "Bulk Import" button to Product Management page
- [ ] Create `CsvPreviewView.xaml`:
  - Top: file path + Browse button + row counters (Valid/Error/Duplicate)
  - Main: DataGrid (editable) with color-coded rows
  - Bottom: Import button (only if valid rows > 0)
- [ ] Create `CsvPreviewViewModel.cs`
- [ ] Implement `CsvParser.cs` using CsvHelper
- [ ] Implement `CsvImportService.ValidateRows(rows)`:
  - Check each required field
  - Check barcode uniqueness against DB
  - Return list of `CsvRowResult` with status + error message
- [ ] Color-code DataGrid rows:
  - 🟢 Green border = valid
  - 🔴 Red border = missing field (show tooltip with error)
  - 🟡 Yellow border = duplicate barcode
- [ ] Allow inline edit of any cell in DataGrid — re-validate on change
- [ ] Allow delete row button per row
- [ ] Import button: only imports Green rows → creates products + generates QR for each
- [ ] Show success notification: "23 products imported successfully"

**CSV Format:**
```
Name,Category,Price,Stock,ExpiryDate,Manufacturer,Barcode
Panadol 500mg,Painkiller,150,200,2026-08-01,GSK,BAR001
```

**Deliverable:** Full CSV preview workflow with validation and import.

---

### PHASE 6 — POS / Billing (Cashier)
**Goal:** Cashier searches products, builds cart, processes order, updates stock.

- [ ] Create `POSView.xaml`:
  - Left panel (2*): Product search + WrapPanel product cards
  - Right panel (1*): Cart list (StackPanel) + totals + Checkout button
- [ ] Create `POSViewModel.cs` with cart ObservableCollection
- [ ] Product search: real-time filter on Name/Category/Barcode
- [ ] Add to Cart: add product, increment qty if already in cart
- [ ] Cart item: show name, qty, unit price, subtotal; remove button
- [ ] Discount field: apply % discount to total
- [ ] Checkout:
  - Create Order record
  - Create OrderItem records
  - Deduct stock for each product
  - Create StockHistory records
  - Generate PDF bill
  - Show success + open PDF

**Validation:**
- Cart must not be empty
- Product stock must be >= requested quantity (show "Insufficient stock")
- Discount must be 0-100

**Deliverable:** Full POS workflow with stock update.

---

### PHASE 7 — PDF Bill Generation
**Goal:** Professional bill PDF generated after every order.

- [ ] Implement `PdfGenerator.GenerateBill(order)` using QuestPDF
- [ ] Bill layout:
  - Header: PharmaCare logo, pharmacy name, address, phone
  - Bill info: Bill#, Date, Cashier name
  - Items table: Name | Qty | Unit Price | Subtotal
  - QR code per item (small, beside product name)
  - Totals: Subtotal, Discount, **Final Amount**
  - Footer: "Thank you for your purchase"
- [ ] Save PDF to `/Bills/Bill_{orderId}_{date}.pdf`
- [ ] Store path in Order.BillPdfPath
- [ ] Auto-open PDF after generation
- [ ] Customer can also download bill from order history

**Deliverable:** PDF bill with QR codes generated and saved.

---

### PHASE 8 — Manager Dashboard & Inventory
**Goal:** Manager can view all orders, manage inventory, reorder products, and view reports.

- [ ] Create `DashboardView.xaml` (Manager-specific dashboard):
  - Top: Overview cards (Today's Sales, Total Orders, Low Stock, Pending Orders)
  - Chart: Sales trend graph (last 7 days)
  - Recent orders table (DataGrid, last 20)
- [ ] Create `InventoryView.xaml`:
  - Current stock levels DataGrid with sort/filter
  - Low stock threshold alerts (items below 20)
  - Stock adjustment form (add/deduct stock manually)
  - Reorder suggestions based on sales velocity
- [ ] Create `OrdersView.xaml`:
  - Filter by date range, status (Pending/Completed/Cancelled)
  - View all customer orders (not just own)
  - Order detail expansion
  - Cancel order capability
- [ ] Create `ReportsView.xaml` (Manager):
  - Weekly/Monthly sales summary
  - Top selling products
  - Revenue trends
  - Export to PDF

**Deliverable:** Manager dashboard with full inventory and order oversight.

---

### PHASE 9 — Admin Dashboard & System Management
**Goal:** Admin sees system overview, manages users, monitors performance, exports data.

- [ ] Create `DashboardView.xaml` (Admin-specific):
  - UniformGrid (4 cols): Total Users, Total Products, Total Revenue, System Health
  - User activity log
  - Database statistics
  - System alerts
- [ ] Enhanced user management with role assignment
- [ ] System configuration panel (settings)
- [ ] Audit logs viewer
- [ ] Data export functionality (JSON/CSV of all entities)

**Deliverable:** Complete admin system dashboard.

---

### PHASE 10 — Polish & Final QA
**Goal:** Production-ready, no crashes, consistent UI.

- [ ] Apply consistent margins/padding using Theme.xaml spacing variables
- [ ] Add loading indicators (ProgressBar/spinner) on all async DB calls
- [ ] Add empty states ("No products found", "No orders yet")
- [ ] Test all validation messages show correctly
- [ ] Test role-based access: login as each role and verify menu items
- [ ] Test CSV import with: valid file, missing fields, duplicate barcodes
- [ ] Test PDF bill opens and is readable
- [ ] Test QR codes scan correctly (use phone QR scanner)
- [ ] Handle DB exceptions with user-friendly messages
- [ ] Final UI review: consistent fonts, colors, spacing across all views

---

## 📋 Validation Rules Summary

| Field | Rule |
|---|---|
| Email | Not empty, valid format (regex) |
| Password | Not empty, min 6 characters |
| Product Name | Not empty |
| Product Price | Not empty, must be decimal > 0 |
| Product Stock | Not empty, must be integer >= 0 |
| Product Expiry | Not empty, must be valid date, must be future |
| Barcode | Not empty, must be unique in DB |
| Category | Not empty |
| CSV Name | Required (row marked red) |
| CSV Price | Required, numeric > 0 |
| CSV Barcode | Must not exist in DB (row marked yellow) |
| Cart Checkout | Cart not empty, sufficient stock per item |
| Discount | Must be 0–100 |

---
