using Microsoft.EntityFrameworkCore;
using red_social_backend.Core.Domain.Entities;
using red_social_backend.Core.Domain.interfaces;
using red_social_backend.Infrastructure.Data;

namespace red_social_backend.Infrastructure.repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {

        private readonly AppDbContext _context;

        public RefreshTokenRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<RefreshToken?> getByToken(string token)
        {
            var refreshToken = await _context.RefreshTokens.FirstOrDefaultAsync(
                t => t.Token == token);
            return refreshToken;
        }

        public async Task<RefreshToken> CreateRefreshToken(Guid userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new Exception("Usuario no encontrado");
            var refreshToken=  new RefreshToken { Token= generateRefreshToken(), ExpiresAt = DateTime.UtcNow.AddDays(7), UserId = userId, User=user };
            await _context.RefreshTokens.AddAsync(refreshToken);
            await _context.SaveChangesAsync();
            return refreshToken;
        }

        public async Task<bool> IsRevoke(string token)
        {
            var refreshToken = await _context.RefreshTokens.FirstOrDefaultAsync(
                t => t.Token == token);
            return refreshToken?.IsRevoked ?? false;
        }

        public async Task<bool> RevokeRefresh(string token)
        {
            var refreshToken = await _context.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == token);
            if(refreshToken == null || refreshToken.IsRevoked == true)
            {
                return false;
            }

            refreshToken.IsRevoked = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public string generateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }
    }
}
