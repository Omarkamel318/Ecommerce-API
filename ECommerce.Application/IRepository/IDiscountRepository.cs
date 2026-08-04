using ECommerce.Domain.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.IRepository
{
    public interface IDiscountRepository : IRepository<Discount>
    {
        public Task<IReadOnlyList<Discount>> GetActiveDiscountsAsync();
        public Task<Discount?> GetWithProductsAsync(int id);
    }
}
