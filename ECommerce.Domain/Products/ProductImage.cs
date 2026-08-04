namespace ECommerce.Domain.Products
{
    public class ProductImage : BaseEntity
    {
        public string ImageUrl { get; set; }
        public bool IsPrimary { get; set; } = false;
        public int DisplayOrder { get; set; }
        public int ProductColorId { get; set; }
        public ProductColor ProductColor { get; set; }
    }
}