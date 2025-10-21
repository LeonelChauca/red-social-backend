using Core.Domain.Interfaces;
using MediatR;
using red_social_backend.Core.Application.DTOs.Person;
using red_social_backend.Core.Application.DTOs.User;

namespace red_social_backend.Core.Application.UseCases.Persona.query
{
    public class GetAllPersonasHandler : IRequestHandler<GetAllPersonasQuery, List<PersonDto>>
    {
        private readonly IPersonRepository _personRepository;

        public GetAllPersonasHandler(IPersonRepository personRepository)
        {
            _personRepository = personRepository;
        }
        
        public async Task<List<PersonDto>> Handle(GetAllPersonasQuery request, CancellationToken cancellationToken)
        {
            var personas = await _personRepository.GetAll();
            var personDtos = personas.Select(p => new PersonDto
            {
                Nombre = p.Nombre,
                ApellidoPaterno = p.ApellidoPaterno,
                ApellidoMaterno = p.ApellidoMaterno,
                CorreoElectronico = p.CorreoElectronico,
                FechaNacimiento = p.FechaNacimiento,
                Telefono = p.Telefono,
                Direccion = p.Direccion,
                Ciudad = p.Ciudad,
                User = p.User != null
                    ? new UserDto
                    {
                        NombreUsuario = p.User.NombreUsuario,
                        Rol = p.User.Rol
                    }
                    : null
            }).ToList();
            return personDtos;
        }

        
    }
}
