using ECommerce.Application.DTOs.Requestes.Products;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Validators.DiscountValidators
{
    public class DiscountRequestValidator : AbstractValidator<DiscountRequest>
    {
        private static readonly string[] AllowedTypes = { "Percentage", "FixedAmount" };

        public DiscountRequestValidator()
        {
            RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);

            RuleFor(x => x.Description)
                .MaximumLength(1000);

            RuleFor(x => x.Type)
                .NotEmpty()
                .Must(t => AllowedTypes.Contains(t))
                .WithMessage($"Type must be one of: {string.Join(", ", AllowedTypes)}.");

            RuleFor(x => x.Value)
                .GreaterThan(0);

            RuleFor(x => x.Value)
                .LessThanOrEqualTo(100)
                .When(x => x.Type == "Percentage")
                .WithMessage("Percentage discount value cannot exceed 100.");

            RuleFor(x => x.MaxDiscountAmount)
                .GreaterThan(0)
                .When(x => x.MaxDiscountAmount.HasValue);

            RuleFor(x => x.StartDate)
                .LessThan(x => x.EndDate)
                .WithMessage("Start date must be before end date.");

        }
    }
}
