using ECommerce.Domain.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.DTOs.Responses.Products
{
    public class ProductSummaryResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? GenderName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string? PrimaryImageUrl { get; set; } 
        public decimal? DiscountedPrice { get; set; }
        public bool InStock { get; set; }
        public IReadOnlyList<ProductColorResponse> Colors { get; set; } = new List<ProductColorResponse>();
    }
}
