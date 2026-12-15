using ECommerce.Domain.Carts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.DTOs.Responses.Carts
{
    public class CartItemResponse
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ColorName { get; set; } = string.Empty;
        public string SizeName { get; set; } = string.Empty;
        public string ImgUrl { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public decimal? DiscountedUnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal => (DiscountedUnitPrice ?? UnitPrice) * Quantity;
    }
}
