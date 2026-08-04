using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Orders
{
    public class Order : BaseEntity, IAudit
    {
        public int UserId { get; set; }
        public OrderState State { get; set; }
        public decimal TotalAmount { get; set; }

        public string FName { get; set; } = string.Empty;
        public string LName { get; set; } = string.Empty;
        public string ShippingPhoneNumber { get; set; } = string.Empty;
        public string ShippingAdress { get; set; } = string.Empty;
        public string ShippingCity { get; set; } = string.Empty;
        public string ShippingCountry { get; set; } = string.Empty;


        public DateTime CreatedAt { get; set ; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

        public void SetUpdate()
        {
            UpdatedAt = DateTime.Now;
        }
    }
}
