using ECommerce.Application.DTOs.Requestes.Products;
using ECommerce.Application.Validators.FileValidators;
using ECommerce.Application.Validators.ProductsValidators;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Validators.CategoriesValidators
{
    public class CategoryRequestValidator : AbstractValidator<CategoryRequest>
    {
        public CategoryRequestValidator()
        {
            RuleFor(x => x.Name)
                 .NotEmpty()
                 .MaximumLength(100);

            RuleFor(x => x.Description)
                .MaximumLength(500);

            RuleFor(x => x.ParentCategoryId)
                .GreaterThan(0)
                .When(x => x.ParentCategoryId.HasValue);

            RuleFor(x => x.Image)
                .MustBeValidImage()
                .When(x => x.Image is not null);
        }
    }
}
