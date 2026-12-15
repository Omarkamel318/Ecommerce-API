
namespace ECommerce.Domain.Products
{
    public class ProductColor : BaseEntity
    {
        public int productId { get; set; }
        public int ColorId { get; set; }
        public Color Color { get; set; }
        public Product Product { get; set; }
        public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
        public ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();
    }
}