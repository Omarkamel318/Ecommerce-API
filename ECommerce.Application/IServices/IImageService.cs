using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.IServices
{
    public interface IImageService
    {
        Task<string> SaveImageAsync(IFormFile file, string folder);
        void DeleteImage(string imageUrl);
        void DeleteFolder(string folderPath);

    }
}
