using ECommerce.Domain.Products;

namespace ECommerce.Application.DTOs.Responses.Products
{
    public class ProductColorDetailsResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Hexcode { get; set; }
        public ICollection<ProductImageResponse> Images { get; set; } = new List<ProductImageResponse>();
        public ICollection<ProductVariantResponse> ProductVariants { get; set; } = new List<ProductVariantResponse>();
    }
}