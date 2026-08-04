using ECommerce.Application.DTOs.Requestes.Products;
using ECommerce.Application.DTOs.Responses.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.IServices.Products
{
    public interface IDiscountService
    {
        Task<IReadOnlyList<DiscountResponse>> GetAllAsync();
        Task<IReadOnlyList<DiscountResponse>> GetActiveAsync();
        Task<DiscountResponse> GetByIdAsync(int id);
        Task<DiscountWithProductsResponse> GetByIdWithProductsAsync(int id);
        Task<DiscountResponse> CreateAsync(DiscountRequest request);
        Task<DiscountResponse> UpdateAsync(int id, DiscountRequest request);
        Task<DiscountResponse> ToggleActiveAsync(int id);
        Task DeleteAsync(int id);
    }
}
