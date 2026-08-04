using ECommerce.Application.DTOs.Requestes.Products;
using ECommerce.Application.Validators.FileValidators;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Validators.ProductsValidators
{
    public class ProductImageRequestValidator : AbstractValidator<ProductImageRequest>
    {
        public ProductImageRequestValidator()
        {
            RuleFor(i=>i.Image).MustBeValidImage();

            RuleFor(i => i.DisplayOrder).GreaterThanOrEqualTo(0);
        }
    }

  
}
