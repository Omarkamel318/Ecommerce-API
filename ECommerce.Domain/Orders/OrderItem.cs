using ECommerce.Domain.Products;

namespace ECommerce.Domain.Orders
{
    public class OrderItem : BaseEntity
    {
        public int Qty { get; set; }
        public decimal LinePrice { get; set; } 

        //public int ProductId { get; set; }
        //public string ProductName { get; set; } = string.Empty;
        //public string ProductColor { get; set; } = string.Empty;
        //public string ProductSize { get; set; } = string.Empty;
        //public string DiscountName { get; set; } = string.Empty;
        //public decimal DiscountValue { get; set; }
        //public decimal DiscountedUnitPrice { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public int ProductVariantId { get; set; }
        public ProductVariant ProductVariant { get; set; }
    }
}