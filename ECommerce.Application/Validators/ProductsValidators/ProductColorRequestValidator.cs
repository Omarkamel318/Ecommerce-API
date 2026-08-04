using ECommerce.Application.DTOs.Requestes.Products;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Validators.ProductsValidators
{
    public class ProductColorRequestValidator : AbstractValidator<ProductColorRequest>
    {
        public ProductColorRequestValidator()
        {
            RuleFor(x => x.ColorId)
            .GreaterThan(0);

            RuleFor(x => x.ProductVariants)
                .NotEmpty()
                .WithMessage("A color must have at least one size.");

            RuleFor(x => x.ProductVariants)
                .Must(variants => variants.Select(v => v.SizeId).Distinct().Count() == variants.Count)
                .When(x => x.ProductVariants.Count > 0)
                .WithMessage("Duplicate sizes are not allowed for the same color.");

            RuleForEach(x => x.ProductVariants)
                .SetValidator(new ProductVariantRequestValidator());

            RuleForEach(x => x.Images)
                .SetValidator(new ProductImageRequestValidator());

            RuleFor(x => x.Images)
                .Must(images => images.Count(i => i.IsPrimary) == 1)
                .When(x => x.Images.Count > 0)
                .WithMessage("Only one image per color can be marked as primary.");
        }
    }
}
