using Inventory.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Domain.Interfaces
{
    public interface IProductRepository
    {
        Task<bool> AddProductAsync(Product product);
        Task<bool> UpdateProductAsync(Product product);
        Task<bool> DeleteProductAsync(int productId);
        Task<Product?> GetProductByIdAsync(int productId);
        Task<List<Product>> GetAllProductsAsync();
        Task<List<Product>> SearchProductsAsync(string searchText);
    }

}
