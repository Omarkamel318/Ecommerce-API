using Microsoft.AspNetCore.Http;

namespace ECommerce.Application.DTOs.Requestes.Products
{
    public class ProductImageRequest
    {
        public IFormFile Image { get; set; } = null!;
        public bool IsPrimary { get; set; } = false;
        public int DisplayOrder { get; set; } = 0;
    }
}