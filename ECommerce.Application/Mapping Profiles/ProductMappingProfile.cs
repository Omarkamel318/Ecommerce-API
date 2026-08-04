using AutoMapper;
using ECommerce.Application.DTOs.Requestes.Products;
using ECommerce.Application.DTOs.Responses.Products;
using ECommerce.Domain.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Mapping_Profiles
{
    public class ProductMappingProfile : Profile 
    {
        public ProductMappingProfile()
        {

            CreateMap<Category, CategoryResponse>();

            CreateMap<Category, CategoryDetailsResponse>()
                .ForMember(cdr=>cdr.HasChildren,
                opt=>opt.MapFrom(c=>c.Subcategories.Any()));
         


            CreateMap<Gender, GenderResponse>();

            CreateMap<Color, ColorResponse>();

            CreateMap<Size, SizeResponse>();

            CreateMap<Discount, DiscountResponse>()
                .ForMember(dr=>dr.Type,
                opt=>opt.MapFrom(d=>d.DiscountType.ToString()))
                .ForMember(dr => dr.Status,
                opt => opt.MapFrom(d => CalculateStatus(d)));

            CreateMap<Discount, DiscountWithProductsResponse>()
                .ForMember(dr => dr.Type,
                opt => opt.MapFrom(d => d.DiscountType.ToString()))
                .ForMember(dr => dr.Status,
                opt => opt.MapFrom(d => CalculateStatus(d)));


            CreateMap<ProductImage, ProductImageResponse>();

            CreateMap<ProductVariant, ProductVariantResponse>()
                .ForMember(pvr=>pvr.SizeName,
                opt=>opt.MapFrom(pv=>pv.Size.Name))
                .ForMember(pvr => pvr.SizeId,
                opt => opt.MapFrom(pv => pv.Size.Id))
                .ForMember(pvr => pvr.SortOrder,
                opt => opt.MapFrom(pv => pv.Size.SortOrder));

            CreateMap<ProductColor, ProductColorResponse>()
                .ForMember(pcr=>pcr.Name,
                opt=>opt.MapFrom(pc=>pc.Color.Name))
                .ForMember(pcr => pcr.Hexcode,
                opt => opt.MapFrom(pc => pc.Color.Hexcode));

            CreateMap<ProductColor, ProductColorDetailsResponse>()
                .ForMember(pcdr=>pcdr.Name,
                opt=>opt.MapFrom(pc=>pc.Color.Name))
                .ForMember(pcdr => pcdr.Hexcode,
                opt => opt.MapFrom(pc => pc.Color.Hexcode))
                .ForMember(pcdr => pcdr.Id,
                opt => opt.MapFrom(pc => pc.Color.Id));

            CreateMap<Product, ProductSummaryResponse>()
                .ForMember(psr=>psr.CategoryName,
                opt=>opt.MapFrom(p=>p.Category.Name))
                .ForMember(psr => psr.GenderName,
                opt => opt.MapFrom(p => p.Gender.Name))
                .ForMember(psr => psr.Colors,
                opt => opt.MapFrom(p => p.ProductColors))
                .ForMember(psr => psr.DiscountedPrice,
                opt => opt.MapFrom(p => CalculateDiscountedPrice(p)))
                .ForMember(psr => psr.InStock,
                opt => opt.MapFrom(p => p.ProductColors.SelectMany(pc=>pc.ProductVariants).Any(v=>v.StockQty > 0)))
                .ForMember(psr => psr.PrimaryImageUrl,
                opt => opt.MapFrom(p => p.ProductColors.FirstOrDefault().Images.FirstOrDefault(i=>i.IsPrimary).ImageUrl));

            CreateMap<Product, ProductDetailResponse>()
                .ForMember(pdr => pdr.DiscountedPrice,
                 opt => opt.MapFrom(p =>CalculateDiscountedPrice(p)))
                .ForMember(pdr => pdr.Colors,
                 opt => opt.MapFrom(p =>p.ProductColors));


            CreateMap<ProductColorRequest, ProductColor>()
                .ForMember(pc=>pc.Images,
                opt=>opt.Ignore());

            CreateMap<ProductVariantRequest, ProductVariant>();

            CreateMap<ProductRequest, Product>()
                .ForMember(p => p.ProductColors,
                opt => opt.MapFrom(cpr => cpr.Colors));

            CreateMap<CategoryRequest, Category>();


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

        private static string CalculateStatus(Discount discount)
        {
            var now = DateTime.UtcNow;

            if (discount.EndDate < now)
                return "Expired";

            if (!discount.IsActive)
                return "Deactivated";

            if (discount.StartDate > now)
                return "Scheduled";

            return "Active";
        }

    }


}
