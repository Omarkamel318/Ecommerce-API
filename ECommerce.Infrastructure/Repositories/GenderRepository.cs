using ECommerce.Application.IRepository;
using ECommerce.Domain.Products;
using ECommerce.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Repositories
{
    public class GenderRepository : Repository<Gender>, IGenderRepository
    {
        public GenderRepository(ApplicationDbContext context):base(context) 
        {
            
        }
        public async Task<IReadOnlyList<Gender>> FindAsync(Expression<Func<Gender, bool>> predicate)
            => await dbSet.Where(predicate).ToListAsync();

        public Task<IReadOnlyList<Gender>> GetAllWithCategoriesAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Gender?> GetWithCategoriesAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
