using ECommerce.Application.DTOs.Requestes.Products;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Validators.ProductsValidators
{
    public class ProductVariantRequestValidator : AbstractValidator<ProductVariantRequest>
    {
        public ProductVariantRequestValidator()
        {
            RuleFor(x => x.SizeId)
           .GreaterThan(0);

        }
    }
}
