using ECommerce.Application.IRepository;
using ECommerce.Domain.Carts;
using ECommerce.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Repositories
{
    public class CartRepository : Repository<Cart>, ICartRepository
    {

        public CartRepository(ApplicationDbContext context) : base(context) 
        {

        }

        public async Task<Cart?> GetByGuestIdAsync(string guestId)
            => await dbSet
            .Include(c=>c.Items)
                .ThenInclude(ci=>ci.ProductVariant)
                    .ThenInclude(pv=>pv.Size)
            .Include(c => c.Items)
                .ThenInclude(ci => ci.ProductVariant)
                    .ThenInclude(pv=>pv.ProductColor)
                        .ThenInclude(pc=>pc.Color)
            .Include(c => c.Items)
                .ThenInclude(ci => ci.ProductVariant)
                    .ThenInclude(pv => pv.ProductColor)
                        .ThenInclude(pc=>pc.Product)
            .Include(c => c.Items)
                .ThenInclude(ci => ci.ProductVariant)
                    .ThenInclude(pv => pv.ProductColor)
                        .ThenInclude(pc => pc.Product)
                            .ThenInclude(p=>p.Discount)
            .Include(c => c.Items)
                .ThenInclude(ci => ci.ProductVariant)
                    .ThenInclude(pv => pv.ProductColor)
                        .ThenInclude(pc=>pc.Images)
            .FirstOrDefaultAsync(c => c.GuestId == guestId);

        public Task<Cart?> GetByUserIdAsync(int userId)
            => dbSet
            .Include(c => c.Items)
                .ThenInclude(ci => ci.ProductVariant)
                    .ThenInclude(pv => pv.Size)
            .Include(c => c.Items)
                .ThenInclude(ci => ci.ProductVariant)
                    .ThenInclude(pv => pv.ProductColor)
                        .ThenInclude(pc => pc.Color)
            .Include(c => c.Items)
                .ThenInclude(ci => ci.ProductVariant)
                    .ThenInclude(pv => pv.ProductColor)
                        .ThenInclude(pc => pc.Product)
            .Include(c => c.Items)
                .ThenInclude(ci => ci.ProductVariant)
                    .ThenInclude(pv => pv.ProductColor)
                        .ThenInclude(pc => pc.Product)
                            .ThenInclude(p => p.Discount)
            .Include(c => c.Items)
                .ThenInclude(ci => ci.ProductVariant)
                    .ThenInclude(pv => pv.ProductColor)
                        .ThenInclude(pc => pc.Images)
            .FirstOrDefaultAsync(c => c.UserId == userId);
    }
}
