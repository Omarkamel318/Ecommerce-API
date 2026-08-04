using ECommerce.Application.Common_Responses;
using ECommerce.Application.DTOs.Requestes.Products;
using ECommerce.Application.DTOs.Responses.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.IServices.Products
{
    public interface IProductService
    {
        Task<PagedResponse<ProductSummaryResponse>> GetAllAsync(ProductsFilterRequest filter);
        Task<ProductDetailResponse> GetByIdAsync(int id);
        Task<ProductDetailResponse> CreateAsync(ProductRequest request);
        Task<ProductDetailResponse> UpdateAsync(int id, ProductRequest request);
        Task DeleteAsync(int id);
    }
}
