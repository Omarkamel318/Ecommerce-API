using ECommerce.Application.IRepository;
using ECommerce.Domain.Products;
using ECommerce.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Repositories
{
    public class DiscountRepository : Repository<Discount>, IDiscountRepository
    {
        public DiscountRepository(ApplicationDbContext context):base(context) 
        {
            
        }
        public async Task<IReadOnlyList<Discount>> GetActiveDiscountsAsync()
        {
            DateTime now = DateTime.UtcNow;
            return await dbSet.Where(d=>d.IsActive
                                && 
                                d.StartDate <= now
                                && 
                                d.EndDate >= now).ToListAsync();
        }

        public async Task<Discount?> GetWithProductsAsync(int id)
            => await dbSet.Include(d => d.Products)
                           .FirstOrDefaultAsync(d=> d.Id == id);
    }
}
