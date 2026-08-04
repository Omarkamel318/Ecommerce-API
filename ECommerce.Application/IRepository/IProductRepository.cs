using ECommerce.Application.DTOs.Requestes.Products;
using ECommerce.Domain.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.IRepository
{
    public interface IProductRepository : IRepository<Product>
    {
        public Task<Product?> GetWithDetailsAsync(int id);

        public Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(ProductsFiltersParammeters parameters);

    }
}
