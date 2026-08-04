using ECommerce.Application.DTOs.Responses.Products;
using ECommerce.Domain.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.IRepository
{
    public interface ICategoryRepository : IRepository<Category>
    {
         Task<Category?> GetWithFullDetailsAsync(int id);
        Task<bool> IsLeafAsync(int CategoryId);
         Task<bool> IsExistAsync(int CategoryId);
         Task<bool> HasProductsAsync(int CategoryId);
        Task<IReadOnlyList<Category>> GetRootCategoriesAsync();
        Task<IReadOnlyList<Category>> GetRootCategoriesWithSubCategoriesAsync();
        Task<IReadOnlyList<Category>> GetChildrenAsync(int parentId);
        Task<IReadOnlySet<int>> GetDescendantIdsAsync(int categoryId);




    }
}
