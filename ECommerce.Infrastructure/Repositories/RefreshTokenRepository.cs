using ECommerce.Application.IRepository;
using ECommerce.Domain.Tokens;
using ECommerce.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<RefreshToken> _dbSet;

        public RefreshTokenRepository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = context.Set<RefreshToken>();
        }
        public async Task RevokeAllTokensForUser(int userId)
        {
            IReadOnlyList<RefreshToken> refreshTokens =await _dbSet.Where(rt=>rt.UserId == userId && !rt.IsRevoked).ToListAsync();
            foreach (RefreshToken token in refreshTokens)
            {
                token.IsRevoked = true;
            }
        }

        public async Task<RefreshToken?> GetRefreshTokenAsync(string token)
            => await _dbSet.FirstOrDefaultAsync(rt => rt.Token == token);

        public async Task AddAsync(RefreshToken refreshToken)
            => await _dbSet.AddAsync(refreshToken);

        public void UpdateAsync(RefreshToken refreshToken)
                    => _dbSet.Update(refreshToken);

    }
}
