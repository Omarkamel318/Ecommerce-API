namespace ECommerce.Domain.Orders
{
    public enum OrderState
    {
        Pending,
        Confirmed,
        Shipped,
        Cancelled,
        Delivered,
        Refounded
    }
}