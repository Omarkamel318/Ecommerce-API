using ECommerce.Application.DTOs.Requestes.Products;
using ECommerce.Application.DTOs.Responses.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.IServices.Products
{
    public interface ICategoryService
    {
        Task<IReadOnlyList<CategoryResponse>> GetAllAsync();
        Task<CategoryDetailsResponse> GetByIdAsync(int id);
        Task<CategoryDetailsResponse> CreateAsync(CategoryRequest request);
        Task<CategoryDetailsResponse> UpdateAsync(int id, CategoryRequest request);
        Task DeleteAsync(int id);
        Task<IReadOnlyList<CategoryDetailsResponse>> GetRootCategoriesAsync();
        Task<IReadOnlyList<CategoryDetailsResponse>> GetChildrenAsync(int parentId);
    }
}
