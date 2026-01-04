using Inventory.Domain.Entity;
using Inventory.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Serilog;

namespace Inventory.Domain.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly string _conn;

        public ProductRepository(string conn)
        {
            _conn = conn;
        }

        public async Task<bool> AddProductAsync(Product product)
        {
            using SqlConnection c = new SqlConnection(_conn);
            string q = @"INSERT INTO Products
                        (Name,Category,Price,Quantity,IsActive,CreatedDate)
                        VALUES(@Name,@Category,@Price,@Qty,1,GETDATE())";

            using SqlCommand cmd = new SqlCommand(q, c);
            cmd.Parameters.AddWithValue("@Name", product.Name);
            cmd.Parameters.AddWithValue("@Category", product.Category);
            cmd.Parameters.AddWithValue("@Price", product.Price);
            cmd.Parameters.AddWithValue("@Qty", product.Quantity);

            await c.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> UpdateProductAsync(Product product)
        {
            using SqlConnection c = new SqlConnection(_conn);
            using SqlCommand cmd = new SqlCommand(
                "UPDATE Products SET Name=@N,Category=@C,Price=@P,Quantity=@Q WHERE ProductId=@Id", c);

            cmd.Parameters.AddWithValue("@Id", product.ProductId);
            cmd.Parameters.AddWithValue("@N", product.Name);
            cmd.Parameters.AddWithValue("@C", product.Category);
            cmd.Parameters.AddWithValue("@P", product.Price);
            cmd.Parameters.AddWithValue("@Q", product.Quantity);

            await c.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> DeleteProductAsync(int productId)
        {
            using SqlConnection c = new SqlConnection(_conn);
            using SqlCommand cmd = new SqlCommand(
                "UPDATE Products SET IsActive=0 WHERE ProductId=@Id", c);

            cmd.Parameters.AddWithValue("@Id", productId);
            await c.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            using SqlConnection c = new SqlConnection(_conn);
            using SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Products WHERE ProductId=@Id AND IsActive=1", c);

            cmd.Parameters.AddWithValue("@Id", id);
            await c.OpenAsync();
            using var r = await cmd.ExecuteReaderAsync();

            if (!await r.ReadAsync()) return null;

            return new Product
            {
                ProductId = (int)r["ProductId"],
                Name = r["Name"].ToString(),
                Category = r["Category"].ToString(),
                Price = (decimal)r["Price"],
                Quantity = (int)r["Quantity"],
                IsActive = (bool)r["IsActive"],
                CreatedDate = (DateTime)r["CreatedDate"]
            };
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            List<Product> list = new();
            using SqlConnection c = new SqlConnection(_conn);
            using SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Products WHERE IsActive=1", c);

            await c.OpenAsync();
            using var r = await cmd.ExecuteReaderAsync();

            while (await r.ReadAsync())
                list.Add(new Product
                {
                    ProductId = (int)r["ProductId"],
                    Name = r["Name"].ToString(),
                    Category = r["Category"].ToString(),
                    Price = (decimal)r["Price"],
                    Quantity = (int)r["Quantity"],
                    IsActive = (bool)r["IsActive"],
                    CreatedDate = (DateTime)r["CreatedDate"]
                });

            return list;
        }

        public async Task<List<Product>> SearchProductsAsync(string text)
        {
            List<Product> list = new();
            using SqlConnection c = new SqlConnection(_conn);
            using SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Products WHERE IsActive=1 AND (Name LIKE @S OR Category LIKE @S)", c);

            cmd.Parameters.AddWithValue("@S", "%" + text + "%");
            await c.OpenAsync();
            using var r = await cmd.ExecuteReaderAsync();

            while (await r.ReadAsync())
                list.Add(new Product
                {
                    ProductId = (int)r["ProductId"],
                    Name = r["Name"].ToString(),
                    Category = r["Category"].ToString(),
                    Price = (decimal)r["Price"],
                    Quantity = (int)r["Quantity"],
                    IsActive = (bool)r["IsActive"],
                    CreatedDate = (DateTime)r["CreatedDate"]
                });

            return list;
        }
    }
}
