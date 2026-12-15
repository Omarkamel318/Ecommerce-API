using AutoMapper;
using ECommerce.Application.DTOs.Responses.Carts;
using ECommerce.Domain.Carts;
using ECommerce.Domain.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Mapping_Profiles
{
    public class CartMappingProfile : Profile
    {
        public CartMappingProfile()
        {
            CreateMap<Cart, CartResponse>();

            CreateMap<CartItem, CartItemResponse>()
                .ForMember(cir => cir.ProductName,
                opt => opt.MapFrom(ci => ci.ProductVariant.ProductColor.Product.Name))
                .ForMember(cir => cir.ColorName,
                opt => opt.MapFrom(ci => ci.ProductVariant.ProductColor.Color.Name))
                .ForMember(cir => cir.UnitPrice,
                opt => opt.MapFrom(ci => ci.ProductVariant.ProductColor.Product.Price))
                .ForMember(cir => cir.SizeName,
                opt => opt.MapFrom(ci => ci.ProductVariant.Size.Name))
                .ForMember(cir => cir.ImgUrl,
                opt => opt.MapFrom(ci => ci.ProductVariant.ProductColor.Images.FirstOrDefault(i => i.IsPrimary).ImageUrl))
                .ForMember(cir => cir.DiscountedUnitPrice,
                opt => opt.MapFrom(ci => CalculateDiscountedPrice(ci.ProductVariant.ProductColor.Product)));
                
                
        }

        private static decimal? CalculateDiscountedPrice(Product product)
        {
            if (product.Discount is null) return null;

            Discount discount = product.Discount;
            DateTime now = DateTime.UtcNow;

            if (!discount.IsActive || discount.StartDate > now || discount.EndDate < now)
                return null;

            decimal discountedPrice = discount.DiscountType switch
            {
                DiscountType.Percentage =>
                    product.Price - Math.Min(
                        product.Price * discount.Value / 100,
                        discount.MaxDiscountAmount ?? decimal.MaxValue),

                DiscountType.FixedAmount =>
                    product.Price - discount.Value,

                _ => product.Price
            };

            // Price can never go below zero
            return Math.Max(0, discountedPrice);
        }

    }
}
