using EAD_Smester_Project.Core;
using EAD_Smester_Project.Models;
using EAD_Smester_Project.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace EAD_Smester_Project.ViewModels;

public sealed class CartItemViewModel : ObservableObject
{
    private int _quantity;

    public CartItemViewModel(Product product)
    {
        Product = product;
        _quantity = 1;
    }

    public Product Product { get; }

    public int Quantity
    {
        get => _quantity;
        set
        {
            if (SetProperty(ref _quantity, value))
            {
                OnPropertyChanged(nameof(LineTotal));
            }
        }
    }

    public decimal LineTotal => Product.UnitPrice * Quantity;
}
