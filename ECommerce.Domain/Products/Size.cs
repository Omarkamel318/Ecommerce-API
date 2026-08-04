namespace ECommerce.Domain.Products
{
    public class Size : BaseEntity
    {
        public string Name { get; set; }
        public int SortOrder { get; set; }
    }
}