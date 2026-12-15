using AutoMapper;
using ECommerce.Application.DTOs.Requestes.Carts;
using ECommerce.Application.DTOs.Responses.Carts;
using ECommerce.Application.IRepository;
using ECommerce.Application.IServices.Carts;
using ECommerce.Domain.Carts;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Services.Carts
{
    public class CartService : ICartService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public CartService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<CartResponse> GetCartAsync(int? userId, string? guestId)
        {
            // cart is exist - cart is not exist
            //Cart? cart = userId.HasValue ? _uow.Carts.GetByUserIdAsync(userId) : _uow.Carts.GetByGuestIdAsync(guestId);

            //if (cart is null)
            //    return new CartResponse
            //    {
            //        GuestId = guestId,
            //        UserId = userId.Value,
            //        Items = new List<CartItemResponse>()
            //    };

            //return _mapper.Map<CartResponse>(cart);


            Cart? cart = await ResolveCartAsync(userId, guestId, createIfMissing: false);
            return cart is null ? EmptyCartResponse(guestId) : _mapper.Map<CartResponse>(cart);
        }

        public async Task<CartResponse> AddItemToCartAsync(int? userId, string? guestId, AddToCartRequest request)
        {
            ProductVariant? variant = await _uow.ProductVariants.GetAsync(request.ProductVariantId)
                ?? throw new NotFoundException(nameof(ProductVariant), request.ProductVariantId);

            if (variant.StockQty <= 0)
                throw new BusinessException("Can't add item sold out");

            Cart? cart = await ResolveCartAsync(userId, guestId, createIfMissing: true);

            CartItem? existingItem = cart!.Items.FirstOrDefault(ci => ci.ProductVariantId == request.ProductVariantId);


            if (existingItem is not null)
            {
                existingItem.Quantity++;
                if (variant.StockQty < existingItem.Quantity)
                    throw new BusinessException("The required quantity is greater than stock quantity");

            }
            else
                cart.Items.Add(new CartItem {
                    ProductVariantId = request.ProductVariantId,
                    Quantity = 1 
                });

            await _uow.SaveChangesAsync();

            return _mapper.Map<CartResponse>(cart);



        }

        public async Task<CartResponse> UpdateCartItemAsync(int? userId, string? guestId, int cartItemId, UpdateCartItemRequest request)
        {
            if (request.Quantity <= 0)
                throw new BusinessException("Quantity must be at least 1.");

            Cart? cart = await ResolveCartAsync(userId, guestId, createIfMissing: false)
                ?? throw new NotFoundException("Cart not found.");

            CartItem item = cart.Items.FirstOrDefault(ci => ci.Id == cartItemId)
                ?? throw new NotFoundException(nameof(CartItem), cartItemId);

            ProductVariant? variant = await _uow.ProductVariants.GetAsync(item.ProductVariantId);

            if (variant.StockQty < request.Quantity)
                throw new BusinessException("The required quantity is greater than stock quantity");

            item.Quantity = request.Quantity;
            await _uow.SaveChangesAsync();

            return _mapper.Map<CartResponse>(cart);
        }

        public async Task RemoveCartItemAsync(int? userId, string? guestId, int cartItemId)
        {
            Cart? cart = await ResolveCartAsync(userId, guestId, createIfMissing: false)
                 ?? throw new NotFoundException("Cart not found.");

            var item = cart.Items.FirstOrDefault(ci => ci.Id == cartItemId)
                ?? throw new NotFoundException(nameof(CartItem), cartItemId);

            cart.Items.Remove(item);
            await _uow.SaveChangesAsync();

        }

        public async Task MergeGuestCartAsync(int userId, string guestId)
        {
            Cart? guestCart = await _uow.Carts.GetByGuestIdAsync(guestId);
            if (guestCart is null)
                return; // nothing to merge — normal case for most logins

            Cart? userCart = await _uow.Carts.GetByUserIdAsync(userId);

            if (userCart is null)
            {
                // No existing cart — the guest cart simply becomes the user's cart
                guestCart.UserId = userId;
                guestCart.GuestId = null;
            }
            else
            {
                // Merge quantities, then discard the guest cart
                foreach (var guestItem in guestCart.Items)
                {
                    CartItem? existing = userCart.Items.FirstOrDefault(ci => ci.ProductVariantId == guestItem.ProductVariantId);

                    if (existing is not null)
                        existing.Quantity += guestItem.Quantity;
                    else
                        userCart.Items.Add(new CartItem {
                            ProductVariantId = guestItem.ProductVariantId, 
                            Quantity = guestItem.Quantity 
                        });
                }

                _uow.Carts.Remove(guestCart);
            }

            await _uow.SaveChangesAsync();
        }

        private async Task<Cart?> ResolveCartAsync(int? userId, string? guestId, bool createIfMissing)
        {
            if (userId is null && guestId is null)
                throw new BusinessException("The visitor is not has identity");

            Cart? cart = userId.HasValue
                ? await _uow.Carts.GetByUserIdAsync(userId.Value)
                : await _uow.Carts.GetByGuestIdAsync(guestId);

            if (cart is not null || !createIfMissing)
                return cart;

            cart = new Cart { UserId = userId, GuestId = userId.HasValue ? null : guestId };
            await _uow.Carts.AddAsync(cart);
            await _uow.SaveChangesAsync();
            return cart;
        }

        private static CartResponse EmptyCartResponse(string? guestId) =>
            new CartResponse {
                GuestId = guestId,
            };
    
}
}
