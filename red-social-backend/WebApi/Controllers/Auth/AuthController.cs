using MediatR;
using Microsoft.AspNetCore.Mvc;
using red_social_backend.Core.Application.DTOs.Auth;
using red_social_backend.Core.Application.UseCases.auth;

namespace red_social_backend.WebApi.Controllers.Auth
{
    [ApiController]
    [Route("api/[controller]")]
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
            return Ok(user);
        }
    }
}
