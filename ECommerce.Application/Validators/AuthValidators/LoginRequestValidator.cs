using ECommerce.Application.DTOs.Requestes.Auth;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Validators.AuthValidators
{
    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(r=>r.Email).NotEmpty().EmailAddress();

            RuleFor(r => r.Password).NotEmpty().MinimumLength(8);
        }
    }
}
