# Pharmacy Point of Sale (POS) Project Plan

## 1. Project Overview
Build a `WPF` desktop application in `C#` for a `Pharmacy POS` system using `MySQL` as the local database and `Entity Framework Core` for data access. The application will support product management, billing, order processing, user authentication, role-based access, reporting, and PDF invoice generation.

## 2. Core Modules

### 2.1 Authentication and Authorization
- Login and logout functionality
- Proper input validation for username, password, and required fields
- Role-based access control
- At least `2 to 3 roles`, such as:
  - `Admin`
  - `Cashier`
  - `Manager`

### 2.2 User and Role Management
- Admin can create, update, delete, and view users
- Admin can assign and modify user roles
- Admin can activate or deactivate users
- Role-based screen access and action restrictions

### 2.3 Product Management
- Add, update, delete, and view products
- Search products by name, category, barcode, or price range
- Track product stock quantity
- Support medicine-related product details such as expiry date and batch number if needed

### 2.4 Billing and Order Processing
- Add products to cart
- Calculate subtotal, discount, tax, and total
- Place orders and save them in the database
- Generate bill number automatically
- Reduce stock after checkout
- Store order history for future reference

### 2.5 PDF Bill Generation
- Generate PDF invoice after order completion
- Include invoice number, date, product list, quantity, unit price, subtotal, total, and customer details if required
- Allow saving and printing the generated bill

### 2.6 Reports and Dashboard
- Admin dashboard with sales overview
- Daily, weekly, and monthly sales summaries
- Best-selling products
- Low-stock items
- Recent orders and quick statistics

## 3. UI / WPF Design Requirements
The interface should use proper WPF layout controls for a clean and responsive design:
- `Grid` for main page structure
- `StackPanel` for vertical/horizontal grouped sections
- `WrapPanel` for card-like item arrangement
- `DockPanel` where suitable for header/footer layout
- `DataGrid` for product lists, users, orders, and reports
- `Border`, `ScrollViewer`, and `TabControl` where helpful for improved usability

## 4. Data Binding and UI Updates
The project must use `WPF data binding` properly:
- Bind collections to `DataGrid`, `ListView`, or product cards
- Use `INotifyPropertyChanged` for property updates
- Use `ObservableCollection` for live list changes
- Support partial UI refresh behavior on:
  - Create
  - Update
  - Delete
- Avoid full page reloads when only one item changes
- Update cart, product list, and order summary dynamically

## 5. Recommended Architecture and Pattern
Use a clean and maintainable structure based on `MVVM`:
- `Views` should contain only UI markup and view-specific code-behind when necessary
- `ViewModels` should contain state, commands, validation, and UI logic
- `Models` should represent entities and data contracts only
- `Services` should contain business logic, PDF generation, QR generation, authentication, and navigation support
- `Repositories` or a data access layer should handle database operations through `Entity Framework Core`
- Reusable logic should be placed in shared helper classes instead of being duplicated
- Common UI elements should be extracted into reusable user controls or templates
- Keep comments only where they add value, such as explaining business rules or non-obvious logic
- Avoid repeating the same function, query, or calculation in multiple places; centralize it in a single service or helper

## 6. Database and Data Layer
- Use local `MySQL`
- Use `Entity Framework Core` with code-first or database-first approach
- Create tables for:
  - Users
  - Roles
  - Products
  - Categories
  - Orders
  - OrderItems
  - Payments
  - StockHistory
  - Audit logs if required
- Maintain proper relationships and constraints

## 7. Navigation Structure
Implement proper navigation between pages/windows:
- `LoginPage` or `LoginWindow`
- `DashboardPage`
- `ProductsPage`
- `BillingPage`
- `OrdersPage`
- `ReportsPage`
- `UsersPage`
- `SettingsPage`

Navigation should:
- Keep the UI smooth and simple
- Show only authorized pages based on role
- Provide clear back/home/logout options

## 8. Novelty Feature
### QR Code for Each Product
- Generate a unique `QR code` for every product
- Print or display the QR code on product details or labels
- Use mobile phone scanning to open product details quickly
- QR scan should show:
  - Product name
  - Price
  - Stock
  - Description
  - Expiry date if available

## 9. Bulk Item Support
- Allow adding multiple items in bulk
- Bulk import from file such as `CSV` or `Excel` or manual multi-entry form
- Validate product data before import
- Insert or update multiple products at once
- Useful for large pharmacy inventories

## 10. Suggested Database Features
- Unique product barcode / QR identifier
- Stock tracking after each sale
- Order and payment history
- User activity logging
- Product expiry tracking for pharmacy items

## 11. Implementation Phases

### Phase 1: Project Setup
- Create WPF solution
- Configure MySQL connection
- Install and configure Entity Framework Core
- Set up initial folders and architecture

### Phase 2: Authentication and Roles
- Build login/logout screens
- Add role-based authorization
- Add user and role management screens for admin

### Phase 3: Product Management
- Build product CRUD screens
- Add search and filtering
- Add stock and category handling

### Phase 4: Billing Module
- Create cart and checkout workflow
- Calculate totals and save orders
- Update inventory automatically

### Phase 5: PDF and QR Features
- Generate bill PDF
- Generate QR code for each product
- Add QR-based product lookup support

### Phase 6: Reporting and Dashboard
- Build admin dashboard
- Add sales and stock reports
- Add order history and summary widgets

### Phase 7: Bulk Import
- Add bulk product upload feature
- Validate and save imported records

### Phase 8: Testing and Refinement
- Test login validation
- Test role restrictions
- Test billing accuracy
- Test stock updates and report accuracy
- Improve UI/UX and navigation

## 12. Recommended Folder Structure
- `Models`
- `Views`
- `ViewModels`
- `Data`
- `Services`
- `Repositories`
- `Helpers`
- `Reports`
- `Assets`
- `Converters`
- `Controls`

## 13. Final Outcome
The final application will be a complete `Pharmacy POS` system with secure login, role management, product handling, billing, PDF invoices, QR code support, bulk product import, and admin reporting.
