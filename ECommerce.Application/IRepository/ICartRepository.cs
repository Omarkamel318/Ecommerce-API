using ECommerce.Domain.Carts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.IRepository
{
    public interface ICartRepository : IRepository<Cart>
    {
        Task<Cart?> GetByGuestIdAsync(string guestId);
        Task<Cart?> GetByUserIdAsync(int userId);
    }
}
