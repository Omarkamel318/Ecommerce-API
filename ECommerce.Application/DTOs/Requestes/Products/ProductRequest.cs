using ECommerce.Domain.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.DTOs.Requestes.Products
{
    public class ProductRequest
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int? GenderId { get; set; }
        public int CategoryId { get; set; }
        public int? DiscountId { get; set; }
        public IReadOnlyList<ProductColorRequest> Colors { get; set; } = new List<ProductColorRequest>();

    }
}
