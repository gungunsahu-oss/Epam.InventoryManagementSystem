using Inventory.Application.DTO;
using Inventory.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.Interfaces
{
    public interface IProductService
    {
        Task<bool> AddProductAsync(ProductCreateDto dto);
        Task<bool> UpdateProductAsync(ProductUpdateDto dto);
        Task<bool> DeleteProductAsync(int productId);
        Task<ProductResponseDto?> GetProductByIdAsync(int productId);
        Task<List<ProductResponseDto>> GetAllProductsAsync();
        Task<List<ProductResponseDto>> SearchProductsAsync(string searchText);
    }
}

