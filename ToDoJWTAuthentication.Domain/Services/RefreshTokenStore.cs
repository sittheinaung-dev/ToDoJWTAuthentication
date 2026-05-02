using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoJWTAuthentication.Database.AppDbContextModels;

namespace ToDoJWTAuthentication.Domain.Services
{
    public class RefreshTokenStore : IRefreshTokenStore
    {
        private readonly AppDbContext _context;

        public RefreshTokenStore(AppDbContext context)
        {
            _context = context;
        }

        public async Task<RefreshToken?> FindByHashAsync(string tokenHash)
        {
            return await _context.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);
        }

        public async Task SaveAsync(RefreshToken token)
        {
            _context.RefreshTokens.Add(token);
            await _context.SaveChangesAsync();
        }

        public async Task RevokeAsync(string tokenHash, string? replacedByHash = null)
        {
            var token = await _context.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);

            if (token != null)
            {
                token.RevokedAtUtc = DateTimeOffset.UtcNow;
                token.ReplacedByTokenHash = replacedByHash;
                await _context.SaveChangesAsync();
            }
        }
    }
}
