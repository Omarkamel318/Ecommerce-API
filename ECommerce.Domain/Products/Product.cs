using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Products
{
    public class Product : BaseEntity, IAudit
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public int? GenderId { get; set; }
        public int CategoryId { get; set; }
        public int? DiscountId { get; set; }
        public Gender? Gender { get; set; }
        public Category Category { get; set; }
        public ICollection<ProductColor> ProductColors { get; set; }
        public Discount? Discount { get; set; }


        public void SetUpdate()
        {
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
