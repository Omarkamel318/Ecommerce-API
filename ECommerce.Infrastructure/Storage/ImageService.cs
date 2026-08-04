using ECommerce.Application.IServices;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Storage
{
    public class ImageService : IImageService
    {
        private readonly string _wwwRootPath;

        // List of allowed image extensions — security: reject non-image uploads
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

        // 5MB max size
        private const long MaxFileSizeBytes = 5 * 1024 * 1024;

        public ImageService(IWebHostEnvironment environment)
        {
            _wwwRootPath = environment.WebRootPath;
        }

        public async Task<string> SaveImageAsync(IFormFile file, string folder)
        {
            // Validate extension
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
                throw new InvalidOperationException(
                    $"File type '{extension}' is not allowed. Allowed types: {string.Join(", ", AllowedExtensions)}");

            // Validate size
            if (file.Length > MaxFileSizeBytes)
                throw new InvalidOperationException(
                    $"File size exceeds the 5MB limit.");

            // Build path: wwwroot/images/{folder}/
            var uploadFolder = Path.Combine(_wwwRootPath, "images", folder);
            Directory.CreateDirectory(uploadFolder); // creates folder if it doesn't exist

            // Generate unique filename — prevents collisions and path traversal attacks
            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadFolder, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            // Return relative URL that the client can use
            return $"/images/{folder}/{fileName}";
        }

        public void DeleteImage(string imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl)) return;

            // Convert relative URL back to physical path
            var filePath = Path.Combine(_wwwRootPath, imageUrl.TrimStart('/'));

            if (File.Exists(filePath))
                File.Delete(filePath);
        }

        public void DeleteFolder(string folderPath)
        {
            if (string.IsNullOrWhiteSpace(folderPath))
                return;

            string fullPath = Path.Combine(_wwwRootPath, "images", folderPath);

            if (!Directory.Exists(fullPath))
                return; // nothing to delete — not an error condition

            Directory.Delete(fullPath, recursive: true);
        }
    }
}
