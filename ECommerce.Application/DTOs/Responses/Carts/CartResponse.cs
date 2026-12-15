using ECommerce.Domain.Carts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.DTOs.Responses.Carts
{
    public class CartResponse
    {
        public string? GuestId { get; set; }
        public ICollection<CartItemResponse> Items { get; set; } = new List<CartItemResponse>();
        public decimal Total => Items.Sum(i => i.LineTotal);
    }
}
