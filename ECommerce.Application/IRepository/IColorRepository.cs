using ECommerce.Domain.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.IRepository
{
    public interface IColorRepository : IRepository<Color>
    {
        Task<bool> AllExistAsync(IReadOnlyList<int> ids);

    }
}
