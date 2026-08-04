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
    public class SizeRepository : Repository<Size>, ISizeRepository
    {
        public SizeRepository(ApplicationDbContext context):base(context) 
        {
            
        }
        public async Task<bool> AllExistAsync(IReadOnlyList<int> ids)
        {
            if (ids.Count == 0)
                return true;

            List<int> idList = ids.Distinct().ToList();


            int existingIds = await dbSet.Where(s => idList.Contains(s.Id)).CountAsync();
            return existingIds == idList.Count;
        }
    }
}
