using MediatR;
using red_social_backend.Core.Application.DTOs.Auth;
using red_social_backend.Core.Domain.Entities;

namespace red_social_backend.Core.Application.UseCases.auth
{
    public class LoginCommand:IRequest<ResponseLoginDto?>
    {
        public LoginDto Data { get; init; }

        public LoginCommand(LoginDto data)
        {
            Data = data;
        }
    }
}
