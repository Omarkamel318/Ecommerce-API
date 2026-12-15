using ECommerce.Application.Common_Responses;
using ECommerce.Application.DTOs.Requestes.Carts;
using ECommerce.Application.DTOs.Responses.Carts;
using ECommerce.Application.IServices.Carts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
           _cartService = cartService;
        }

        [HttpGet]
        public async Task<ActionResult<APIResponse<CartResponse>>> GetCart([FromHeader(Name = "X-Guest-Id")] string? guestId)
        {
            var userId = GetUserIdOrNull();
            var result = await _cartService.GetCartAsync(userId, guestId);
            return Ok(APIResponse<CartResponse>.Ok(result));
        }

        [HttpPost("items")]
        public async Task<ActionResult<APIResponse<CartResponse>>> AddItem(
       [FromBody] AddToCartRequest request,
       [FromHeader(Name = "X-Guest-Id")] string? guestId)
        {
            var userId = GetUserIdOrNull();
            var result = await _cartService.AddItemToCartAsync(userId, guestId, request);
            return Ok(APIResponse<CartResponse>.Ok(result, "Item added to cart."));
        }

        [HttpPut("items/{cartItemId}")]
        public async Task<ActionResult<APIResponse<CartResponse>>> UpdateItem(
       int cartItemId,
       [FromBody] UpdateCartItemRequest request,
       [FromHeader(Name = "X-Guest-Id")] string? guestId)
        {
            var userId = GetUserIdOrNull();
            var result = await _cartService.UpdateCartItemAsync(userId, guestId, cartItemId, request);
            return Ok(APIResponse<CartResponse>.Ok(result));
        }

        [HttpDelete("items/{cartItemId}")]
        public async Task<ActionResult<APIResponse<string>>> RemoveItem(
        int cartItemId,
        [FromHeader(Name = "X-Guest-Id")] string? guestId)
        {
            var userId = GetUserIdOrNull();
            await _cartService.RemoveCartItemAsync(userId, guestId, cartItemId);
            return Ok(APIResponse<string>.Ok("Item removed from cart."));
        }



        private int? GetUserIdOrNull()
        {
            string? claim = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            return claim is null ? null : int.Parse(claim);
        }
    }
}
