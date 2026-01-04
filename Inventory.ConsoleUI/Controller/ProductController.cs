using Inventory.Application.DTO;
using Inventory.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.ConsoleUI.Controller
{
    public class ProductController
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        public async Task Add()
        {
            var dto = new ProductCreateDto();
            Console.Write("Name: "); dto.Name = Console.ReadLine();
            Console.Write("Category: "); dto.Category = Console.ReadLine();
            Console.Write("Price: "); dto.Price = decimal.Parse(Console.ReadLine());
            Console.Write("Qty: "); dto.Quantity = int.Parse(Console.ReadLine());

            Console.WriteLine(await _service.AddProductAsync(dto) ? "Added" : "Failed");
        }

        public async Task ViewAll()
        {
            var list = await _service.GetAllProductsAsync();
            foreach (var p in list)
                Console.WriteLine($"{p.ProductId} {p.Name} {p.Price}");
        }
    }
}
