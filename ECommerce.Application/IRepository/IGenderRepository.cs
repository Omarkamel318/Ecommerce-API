using ECommerce.Domain.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.IRepository
{
    public interface IGenderRepository : IRepository<Gender>
    {
        public Task<IReadOnlyList<Gender>> FindAsync(Expression<Func<Gender, bool>> predicate);
        public Task<Gender?> GetWithCategoriesAsync(int id);
        public Task<IReadOnlyList<Gender>> GetAllWithCategoriesAsync();
    }
}
