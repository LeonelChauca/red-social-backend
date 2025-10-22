using Core.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using red_social_backend.Core.Application.DTOs.Auth;
using red_social_backend.Core.Application.DTOs.User;
using red_social_backend.Core.Application.UseCases.auth;
using red_social_backend.Core.Domain.Entities;
using red_social_backend.Core.Domain.interfaces;
using red_social_backend.Infrastructure.Security;

namespace red_social_backend.Core.Application.UseCases.Auth
{
    public class LoginHandler : IRequestHandler<LoginCommand, ResponseLoginDto?>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenServiceRepository _tokenService;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        public LoginHandler(IUserRepository userRepository, IPasswordHasher passwordHasher, IJwtTokenServiceRepository tokenService, IRefreshTokenRepository refreshTokenRepository)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
            _refreshTokenRepository = refreshTokenRepository;
        }

        public async Task<ResponseLoginDto?> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var dataLogin = new LoginDto
            {
                NombreUsuario = request.Data.NombreUsuario,
                Contrasena = request.Data.Contrasena
            };

            var user = await _userRepository.GetByUserName(dataLogin.NombreUsuario)
                ?? throw new UnauthorizedAccessException("Credenciales Incorrectas");

            var passMatch = _passwordHasher.VerifyPassword(dataLogin.Contrasena, user.Contrasena);

            if (!passMatch)
            {
                throw new UnauthorizedAccessException("Credenciales Incorrectas");
            }

            var accessToken = _tokenService.generateAccessToken(user.IdUsuario, user.NombreUsuario);

            var refreshToken= await _refreshTokenRepository.CreateRefreshToken(user.IdUsuario);


            return new ResponseLoginDto
            {
                Persona=
                {
                    IdPersona = user.Persona.IdPersona,
                    Nombre = user.Persona.Nombre,
                    ApellidoPaterno = user.Persona.ApellidoPaterno,
                    ApellidoMaterno = user.Persona.ApellidoMaterno,
                    CorreoElectronico = user.Persona.CorreoElectronico,
                    FechaNacimiento = user.Persona.FechaNacimiento,
                    Telefono = user.Persona.Telefono,
                    Direccion = user.Persona.Direccion,
                    Ciudad = user.Persona.Ciudad,
                    User = new UserDto
                    {
                        IdUsuario = user.IdUsuario,
                        NombreUsuario = user.NombreUsuario,
                        Rol = user.Rol
                    }
                },
                AccessToken = accessToken,
                RefreshToken=refreshToken
            };
        }
    }
}
