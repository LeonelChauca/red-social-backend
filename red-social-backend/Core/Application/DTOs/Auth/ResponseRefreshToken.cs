using Microsoft.AspNetCore.Authentication.BearerToken;
using red_social_backend.Core.Domain.Entities;

namespace red_social_backend.Core.Application.DTOs.Auth
{
    public class ResponseRefreshToken
    {
        public RefreshToken? refreshToken { get; set; }
        public string AccessToken { get; set; } = string.Empty;
    }
}
