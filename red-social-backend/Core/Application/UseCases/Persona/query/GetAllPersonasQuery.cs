using Core.Application.DTOs;
using MediatR;
using red_social_backend.Core.Application.DTOs.Person;


namespace red_social_backend.Core.Application.UseCases.Persona.query
{
    public class GetAllPersonasQuery : IRequest<List<PersonDto>>
    {
    }
}
