using ECommerce.Domain.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.IRepository
{
    public interface IRefreshTokenRepository
    {
        Task RevokeAllTokensForUser(int userId);
        Task<RefreshToken?> GetRefreshTokenAsync(string token);
        Task AddAsync(RefreshToken refreshToken);
        void UpdateAsync(RefreshToken refreshToken);
    }
}
