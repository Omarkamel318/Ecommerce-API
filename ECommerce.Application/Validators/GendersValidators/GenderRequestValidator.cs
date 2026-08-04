using ECommerce.Application.DTOs.Requestes.Products;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Validators.GendersValidators
{
    public class GenderRequestValidator : AbstractValidator<GenderRequest>
    {
        public GenderRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(50);
        }
    }
}
