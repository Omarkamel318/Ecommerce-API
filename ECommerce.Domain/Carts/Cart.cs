namespace ECommerce.Domain.Carts
{
    public class Cart: BaseEntity
    {
        public int? UserId { get; set; }
        public string? GuestId { get; set; }
        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
    }
}