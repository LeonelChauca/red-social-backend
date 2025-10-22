using MediatR;
using red_social_backend.Core.Application.DTOs.Auth;

namespace red_social_backend.Core.Application.UseCases.Auth.RefreshToken
{
    public class RefreshTokenCommand : IRequest<ResponseRefreshToken>
    {
        public string RefreshToken { get; set; }
        public RefreshTokenCommand(string token)
        {
            RefreshToken = token;
        }
    }
}
