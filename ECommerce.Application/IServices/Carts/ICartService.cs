using ECommerce.Application.DTOs.Requestes.Carts;
using ECommerce.Application.DTOs.Responses.Carts;
using ECommerce.Domain.Carts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.IServices.Carts
{
    public interface ICartService
    {
        Task<CartResponse> GetCartAsync(int? userId, string? guestId);
        Task<CartResponse> AddItemToCartAsync(int? userId, string? guestId, AddToCartRequest request);
        Task<CartResponse> UpdateCartItemAsync(int? userId, string? guestId, int cartItemId, UpdateCartItemRequest request);
        Task RemoveCartItemAsync(int? userId, string? guestId, int cartItemId);
        Task MergeGuestCartAsync(int userId, string guestId);
    }
}
