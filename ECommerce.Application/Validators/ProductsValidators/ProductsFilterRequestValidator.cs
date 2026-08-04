using ECommerce.Application.DTOs.Requestes.Products;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Validators.ProductsValidators
{
    public class ProductsFilterRequestValidator : AbstractValidator<ProductsFilterRequest>
    {
        public ProductsFilterRequestValidator()
        {
            RuleFor(x => x.MinPrice)
            .LessThanOrEqualTo(x => x.MaxPrice)
            .When(x => x.MinPrice.HasValue && x.MaxPrice.HasValue)
            .WithMessage("MinPrice must not exceed MaxPrice.");
        }
    }
}
