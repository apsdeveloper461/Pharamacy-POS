using EAD_Smester_Project.Models;

namespace EAD_Smester_Project.Services;

public interface IProductService
{
    IReadOnlyList<Product> GetProducts(string? searchTerm = null);
    Product AddProduct(Product product);
    Product UpdateProduct(Product product);
    void DeleteProduct(int productId);
}
