using ECommerce.Application.DTOs.Requestes.Products;
using ECommerce.Application.DTOs.Responses.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.IServices.Products
{
    public interface IGenderService
    {
        Task<IReadOnlyList<GenderResponse>> GetAllAsync();
        Task<GenderResponse> GetByIdAsync(int id);
        Task<GenderResponse> CreateAsync(GenderRequest request);
        Task DeleteAsync(int id);
    }
}
