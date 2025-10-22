using red_social_backend.Core.Domain.Entities;

namespace red_social_backend.Core.Domain.interfaces
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken?> getByToken(string token);
        Task <RefreshToken> CreateRefreshToken(Guid userId);
        Task <bool> IsRevoke(string token);
        Task <bool> RevokeRefresh(string token);

        public string generateRefreshToken();
    }
}
