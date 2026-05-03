using EAD_Smester_Project.Core;
using EAD_Smester_Project.Models;
using EAD_Smester_Project.Services;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows.Input;

namespace EAD_Smester_Project.ViewModels;

public sealed class BillingViewModel : ObservableObject
{
    private readonly IProductService _productService;
    private readonly IOrderService _orderService;
    private readonly User _currentUser;
    private readonly Action _backAction;
    private readonly Action<Order> _viewOrderDetailsAction;

    private string _searchTerm = string.Empty;
    private Product? _selectedProduct;
    private int _selectedQuantity = 1;
    private CartItemViewModel? _selectedCartItem;
    private decimal _discountAmount;
    private string _statusMessage = string.Empty;
    private bool _isStatusError;
    private string _backendErrorMessage = string.Empty;
    private string _selectedProductError = string.Empty;
    private string _selectedQuantityError = string.Empty;
    private string _discountError = string.Empty;

    public BillingViewModel(User currentUser, IProductService productService, IOrderService orderService, Action backAction, Action<Order> viewOrderDetailsAction)
    {
        _currentUser = currentUser;
        _productService = productService;
        _orderService = orderService;
        _backAction = backAction;
        _viewOrderDetailsAction = viewOrderDetailsAction;

        Products = new ObservableCollection<Product>();
        CartItems = new ObservableCollection<CartItemViewModel>();

        CartItems.CollectionChanged += OnCartItemsChanged;

        BackCommand = new RelayCommand(Back);
        SearchCommand = new RelayCommand(Search);
        AddToCartCommand = new RelayCommand(AddToCart, () => SelectedProduct is not null && SelectedQuantity > 0);
        RemoveFromCartCommand = new RelayCommand(RemoveFromCart, () => SelectedCartItem is not null);
        CheckoutCommand = new RelayCommand(Checkout, () => CartItems.Count > 0);

        LoadProducts();
    }

    public ObservableCollection<Product> Products { get; }
    public ObservableCollection<CartItemViewModel> CartItems { get; }

    public string SearchTerm
    {
        get => _searchTerm;
        set => SetProperty(ref _searchTerm, value);
    }

    public Product? SelectedProduct
    {
        get => _selectedProduct;
        set
        {
            if (SetProperty(ref _selectedProduct, value))
            {
                (AddToCartCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }
    }

    public int SelectedQuantity
    {
        get => _selectedQuantity;
        set
        {
            if (SetProperty(ref _selectedQuantity, value))
            {
                (AddToCartCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }
    }

    public CartItemViewModel? SelectedCartItem
    {
        get => _selectedCartItem;
        set
        {
            if (SetProperty(ref _selectedCartItem, value))
            {
                (RemoveFromCartCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }
    }

    public decimal DiscountAmount
    {
        get => _discountAmount;
        set
        {
            if (SetProperty(ref _discountAmount, value))
            {
                OnPropertyChanged(nameof(Total));
            }
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public bool IsStatusError
    {
        get => _isStatusError;
        private set => SetProperty(ref _isStatusError, value);
    }

    public string BackendErrorMessage
    {
        get => _backendErrorMessage;
        private set
        {
            if (SetProperty(ref _backendErrorMessage, value))
            {
                OnPropertyChanged(nameof(HasBackendError));
            }
        }
    }

    public bool HasBackendError => !string.IsNullOrWhiteSpace(BackendErrorMessage);

    public string SelectedProductError
    {
        get => _selectedProductError;
        private set => SetProperty(ref _selectedProductError, value);
    }

    public string SelectedQuantityError
    {
        get => _selectedQuantityError;
        private set => SetProperty(ref _selectedQuantityError, value);
    }

    public string DiscountError
    {
        get => _discountError;
        private set => SetProperty(ref _discountError, value);
    }

    public decimal SubTotal => CartItems.Sum(item => item.LineTotal);
    public decimal Tax => SubTotal * 0.17m;
    public decimal Total => SubTotal + Tax - DiscountAmount;

    public ICommand BackCommand { get; }
    public ICommand SearchCommand { get; }
    public ICommand AddToCartCommand { get; }
    public ICommand RemoveFromCartCommand { get; }
    public ICommand CheckoutCommand { get; }

    private void LoadProducts(string? searchTerm = null)
    {
        Products.Clear();

        foreach (var product in _productService.GetProducts(searchTerm))
        {
            if (product.StockQuantity > 0)
            {
                Products.Add(product);
            }
        }
    }

    private void Search()
    {
        LoadProducts(SearchTerm);
    }

    private void AddToCart()
    {
        ClearFieldErrors();
        ClearBackendError();

        if (SelectedProduct is null || SelectedQuantity <= 0)
        {
            if (SelectedProduct is null)
            {
                SelectedProductError = "Please select a product.";
            }

            if (SelectedQuantity <= 0)
            {
                SelectedQuantityError = "Quantity must be greater than 0.";
            }

            IsStatusError = true;
            StatusMessage = "Please fix highlighted validation errors.";
            return;
        }

        if (SelectedQuantity > SelectedProduct.StockQuantity)
        {
            SelectedQuantityError = $"Available stock is {SelectedProduct.StockQuantity}.";
            IsStatusError = true;
            StatusMessage = $"Only {SelectedProduct.StockQuantity} units available.";
            return;
        }

        var existingItem = CartItems.FirstOrDefault(ci => ci.Product.Id == SelectedProduct.Id);

        if (existingItem is not null)
        {
            var newQuantity = existingItem.Quantity + SelectedQuantity;

            if (newQuantity > SelectedProduct.StockQuantity)
            {
                SelectedQuantityError = $"Available stock is {SelectedProduct.StockQuantity}.";
                IsStatusError = true;
                StatusMessage = $"Cannot exceed available stock ({SelectedProduct.StockQuantity}).";
                return;
            }

            existingItem.Quantity = newQuantity;
        }
        else
        {
            CartItems.Add(new CartItemViewModel(SelectedProduct) { Quantity = SelectedQuantity });
        }

        UpdateTotals();
        IsStatusError = false;
        StatusMessage = $"Added {SelectedQuantity} x {SelectedProduct.Name}";
    }

    private void RemoveFromCart()
    {
        if (SelectedCartItem is null)
        {
            return;
        }

        CartItems.Remove(SelectedCartItem);
        SelectedCartItem = null;
        UpdateTotals();
        IsStatusError = false;
        ClearBackendError();
        StatusMessage = "Item removed from cart.";
    }

    private void Checkout()
    {
        ClearFieldErrors();
        ClearBackendError();

        if (CartItems.Count == 0)
        {
            IsStatusError = true;
            StatusMessage = "Cart is empty.";
            return;
        }

        if (DiscountAmount < 0)
        {
            DiscountError = "Discount cannot be negative.";
            IsStatusError = true;
            StatusMessage = "Discount cannot be negative.";
            return;
        }

        if (DiscountAmount > SubTotal)
        {
            DiscountError = "Discount cannot exceed subtotal.";
            IsStatusError = true;
            StatusMessage = "Discount cannot exceed subtotal.";
            return;
        }

        try
        {
            var orderItems = CartItems.Select(item => new OrderItem
            {
                ProductId = item.Product.Id,
                Quantity = item.Quantity,
                UnitPrice = item.Product.UnitPrice,
                SubTotal = item.LineTotal
            }).ToList();

            var order = _orderService.CreateOrder(_currentUser.Id, orderItems, DiscountAmount);

            IsStatusError = false;
            StatusMessage = $"Order #{order.Id} created successfully. Total: {order.Total:C}";

            CartItems.Clear();
            DiscountAmount = 0;
            SelectedCartItem = null;
            LoadProducts(SearchTerm);
            UpdateTotals();
            _viewOrderDetailsAction(order);
        }
        catch (Exception ex)
        {
            SetBackendError(ex.Message);
            IsStatusError = true;
            StatusMessage = ex.Message;
        }
    }

    private void OnCartItemsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.OldItems is not null)
        {
            foreach (CartItemViewModel item in e.OldItems)
            {
                item.PropertyChanged -= OnCartItemPropertyChanged;
            }
        }

        if (e.NewItems is not null)
        {
            foreach (CartItemViewModel item in e.NewItems)
            {
                item.PropertyChanged += OnCartItemPropertyChanged;
            }
        }

        UpdateTotals();
    }

    private void OnCartItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is not CartItemViewModel item || e.PropertyName != nameof(CartItemViewModel.Quantity))
        {
            return;
        }

        if (item.Quantity <= 0)
        {
            item.Quantity = 1;
        }
        else if (item.Quantity > item.Product.StockQuantity)
        {
            item.Quantity = item.Product.StockQuantity;
            SelectedQuantityError = $"Available stock is {item.Product.StockQuantity}.";
            IsStatusError = true;
            StatusMessage = $"Cannot exceed available stock ({item.Product.StockQuantity}).";
        }

        UpdateTotals();
    }

    private void UpdateTotals()
    {
        OnPropertyChanged(nameof(SubTotal));
        OnPropertyChanged(nameof(Tax));
        OnPropertyChanged(nameof(Total));
        (CheckoutCommand as RelayCommand)?.RaiseCanExecuteChanged();
    }

    private void Back()
    {
        _backAction();
    }

    private void ClearFieldErrors()
    {
        SelectedProductError = string.Empty;
        SelectedQuantityError = string.Empty;
        DiscountError = string.Empty;
    }

    private void SetBackendError(string message)
    {
        BackendErrorMessage = message;
    }

    private void ClearBackendError()
    {
        BackendErrorMessage = string.Empty;
    }
}
