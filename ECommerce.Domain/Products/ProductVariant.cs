namespace ECommerce.Domain.Products
{
    public class ProductVariant : BaseEntity
    {
        public int ProductColorId { get; set; }
        public int SizeId { get; set; }
        public ProductColor ProductColor { get; set; }
        public Size Size { get; set; }
        public int StockQty { get; set; }
    }
}