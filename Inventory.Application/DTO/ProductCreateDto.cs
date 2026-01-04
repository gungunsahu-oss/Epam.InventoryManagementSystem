using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Application.DTO
{
    public class ProductCreateDto
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
