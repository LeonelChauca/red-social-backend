using MediatR;
using Microsoft.AspNetCore.Mvc;
using red_social_backend.Core.Application.DTOs.Auth;
using red_social_backend.Core.Application.UseCases.auth;
using red_social_backend.Core.Application.UseCases.Auth.RefreshToken;

namespace red_social_backend.WebApi.Controllers.Auth
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController:ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpPost("login")]
        public async Task<IActionResult> login([FromBody] LoginDto data)
        {
            var command = new LoginCommand(data);
            var user = await _mediator.Send(command);

            if(user.RefreshToken == null)
            {
                return Unauthorized();
            }

            Response.Cookies.Append("refreshToken", user.RefreshToken.Token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = user.RefreshToken.ExpiresAt
            });

            return Ok(new
            {
                Persona = user.Persona,
                AccessToken = user.AccessToken
            });
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> refresh()
        {
            var refreshToken = Request.Cookies["refreshToken"];
            if (String.IsNullOrEmpty(refreshToken))
            {
                return Unauthorized("No se encontro refresh Token en la cokkie");
            }

            var command = new RefreshTokenCommand(refreshToken);
            var result = await _mediator.Send(command);

            if (result.refreshToken == null)
            {
                return Unauthorized("No se pudo refrescar el token");
            }

            Response.Cookies.Append("refreshToken", result.refreshToken.Token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = result.refreshToken.ExpiresAt
            });

            return Ok(new
            {
                AccessToken = result.AccessToken
            });
        }
    }
}
