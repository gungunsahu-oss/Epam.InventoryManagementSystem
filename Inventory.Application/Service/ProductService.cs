using Inventory.Application.DTO;
using Inventory.Application.Interfaces;
using Inventory.Domain.Entity;
using Inventory.Domain.Interfaces;
using Serilog;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Inventory.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;

        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }

        public async Task<bool> AddProductAsync(ProductCreateDto dto)
        {
            Log.Information("Service: Add product {Name}", dto.Name);

            Product product = new Product
            {
                Name = dto.Name,
                Category = dto.Category,
                Price = dto.Price,
                Quantity = dto.Quantity,
                IsActive = true
            };

            return await _repo.AddProductAsync(product);
        }

        public async Task<bool> UpdateProductAsync(ProductUpdateDto dto)
        {
            Product product = new Product
            {
                ProductId = dto.ProductId,
                Name = dto.Name,
                Category = dto.Category,
                Price = dto.Price,
                Quantity = dto.Quantity
            };

            return await _repo.UpdateProductAsync(product);
        }

        public async Task<bool> DeleteProductAsync(int productId)
        {
            return await _repo.DeleteProductAsync(productId);
        }

        public async Task<ProductResponseDto?> GetProductByIdAsync(int productId)
        {
            var product = await _repo.GetProductByIdAsync(productId);
            return product == null ? null : Map(product);
        }

        public async Task<List<ProductResponseDto>> GetAllProductsAsync()
        {
            return (await _repo.GetAllProductsAsync()).Select(Map).ToList();
        }

        public async Task<List<ProductResponseDto>> SearchProductsAsync(string searchText)
        {
            return (await _repo.SearchProductsAsync(searchText)).Select(Map).ToList();
        }

        private ProductResponseDto Map(Product p)
        {
            return new ProductResponseDto
            {
                ProductId = p.ProductId,
                Name = p.Name,
                Category = p.Category,
                Price = p.Price,
                Quantity = p.Quantity,
                CreatedDate = p.CreatedDate
            };
        }
    }
}


