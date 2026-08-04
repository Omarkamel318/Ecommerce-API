using ECommerce.Application.Common_Responses;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Results;

namespace ECommerce.API.Helper.ValidationResult
{
    public class ApiResponseValidationResultFactory : IFluentValidationAutoValidationResultFactory
    {
        public async Task<IActionResult?> CreateActionResult(ActionExecutingContext context, ValidationProblemDetails validationProblemDetails, IDictionary<IValidationContext, FluentValidation.Results.ValidationResult> validationResults)
        {
            IReadOnlyList<string> errors = context.ModelState
            .SelectMany(kvp => kvp.Value!.Errors)
            .Select(e => e.ErrorMessage).ToList();

            return new BadRequestObjectResult(APIResponse<object>.Fail(errors, "Validation failed."));
        }
    }
}
