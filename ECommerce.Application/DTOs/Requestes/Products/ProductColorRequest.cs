using ECommerce.Application.DTOs.Responses.Products;
using ECommerce.Domain.Products;

namespace ECommerce.Application.DTOs.Requestes.Products
{
    public class ProductColorRequest
    {
        public int ColorId { get; set; }
        public IReadOnlyList<ProductVariantRequest> ProductVariants { get; set; } = new List<ProductVariantRequest>();
        public IReadOnlyList<ProductImageRequest> Images { get; set; } = new List<ProductImageRequest>();

    }
}