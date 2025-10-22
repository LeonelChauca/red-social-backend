using MediatR;
using red_social_backend.Core.Application.DTOs.Auth;
using red_social_backend.Core.Domain.interfaces;

namespace red_social_backend.Core.Application.UseCases.Auth.RefreshToken
{
    public class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, ResponseRefreshToken?>
    {
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IJwtTokenServiceRepository _tokenService;

        public RefreshTokenHandler(IRefreshTokenRepository refreshTokenRepository, IJwtTokenServiceRepository tokenService)
        {
            _refreshTokenRepository = refreshTokenRepository;
            _tokenService = tokenService;
        }


        public async Task<ResponseRefreshToken?> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var refreshToken = await _refreshTokenRepository.getByToken(request.RefreshToken);


            //FALTA VALIDAR FECHA DE EXPIRACION
            if (refreshToken == null || refreshToken.IsRevoked)
            {
                throw new BadHttpRequestException("Token no existe o ya fue revocado");
            }

            var createRefresh = await _refreshTokenRepository.CreateRefreshToken(refreshToken.UserId);

            Console.WriteLine("create refresh",createRefresh);

            if (refreshToken.User==null)
            {
                throw new BadHttpRequestException("Error al obtener el usuario");
            }
            var accessToken = _tokenService.generateAccessToken(refreshToken.UserId, refreshToken.User.NombreUsuario);

            return new ResponseRefreshToken{
                refreshToken = createRefresh,
                AccessToken = accessToken,
            };
        }
    }
}
