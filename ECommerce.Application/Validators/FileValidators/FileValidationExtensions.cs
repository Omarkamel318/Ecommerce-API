using FluentValidation;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Validators.FileValidators
{
    public static class FileValidationExtensions
    {
        private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxImageSizeBytes = 5 * 1024 * 1024;

        public static IRuleBuilderOptions<T, IFormFile> MustBeValidImage<T>(this IRuleBuilder<T, IFormFile> ruleBuilder)
        {
            return ruleBuilder
                //.Must(file => file is not null)
                //.WithMessage("An image file is required.")
                .Must(file => file is null || AllowedImageExtensions.Contains(Path.GetExtension(file.FileName).ToLowerInvariant()))
                .WithMessage($"Image must be one of: {string.Join(", ", AllowedImageExtensions)}.")
                .Must(file => file is null || file.Length <= MaxImageSizeBytes)
                .WithMessage("Image must not exceed 5MB.");
        }
    }
}
