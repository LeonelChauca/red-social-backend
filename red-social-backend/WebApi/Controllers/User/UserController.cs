
using System.ComponentModel.DataAnnotations;
using Core.Application.DTOs;
using Core.Application.UseCases.CreateUserWithPerson;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using red_social_backend.Core.Application.UseCases.Persona.query;

namespace red_social_backend.WebApi.Controllers.User
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }
        
        [HttpPost]
        public async Task<IActionResult> CreateUserWithPerson([FromBody] CreateUserWithPersonDto data)
        {

            var command = new CreateUserWithPersonCommand(data);
            var userId = await _mediator.Send(command);
            return Ok(userId);
            
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPerson()
        {
            var query= new GetAllPersonasQuery();
            var persons= await _mediator.Send(query);
            return Ok(persons);
        }
    }
}