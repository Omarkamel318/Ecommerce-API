using ECommerce.Domain.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.DTOs.Responses.Products
{
    public class ProductDetailResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public decimal? DiscountedPrice { get; set; }
        public GenderResponse? Gender { get; set; }
        public CategoryDetailsResponse Category { get; set; }
        public IReadOnlyList<ProductColorDetailsResponse> Colors { get; set; } = new List<ProductColorDetailsResponse>();
        public DiscountResponse? Discount { get; set; }
    }
}
