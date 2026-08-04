using ECommerce.Application.DTOs.Requestes.Products;
using ECommerce.Application.Validators.ProductsValidators;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Validators
{
    public class ProductRequestValidator : AbstractValidator<ProductRequest>
    {
        public ProductRequestValidator()
        {
            RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

            RuleFor(x => x.Description)
                .MaximumLength(2000);

            RuleFor(x => x.Price)
                .GreaterThan(0);

            RuleFor(x => x.CategoryId)
                .GreaterThan(0);

            RuleFor(x => x.GenderId)
                .GreaterThan(0)
                .When(x => x.GenderId.HasValue);

            RuleFor(x => x.DiscountId)
                .GreaterThan(0)
                .When(x => x.DiscountId.HasValue);

            RuleFor(x => x.Colors)
                .NotEmpty()
                .WithMessage("A product must have at least one color.");

            RuleFor(x => x.Colors)
                .Must(colors => colors.Select(c => c.ColorId).Distinct().Count() == colors.Count)
                .When(x => x.Colors.Count() > 0)
                .WithMessage("Duplicate colors are not allowed for the same product.");

            RuleForEach(x => x.Colors)
                .SetValidator(new ProductColorRequestValidator());
        }
    }
}
