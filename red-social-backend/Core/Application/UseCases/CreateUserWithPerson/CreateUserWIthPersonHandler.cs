using Core.Application.UseCases.CreateUserWithPerson;
using Core.Domain.Interfaces;
using MediatR;
using red_social_backend.Core.Domain.Entities;
using red_social_backend.Core.Domain.interfaces;

namespace Core.Application.UseCases.CreateUserWithPersonHandler
{
    public class CreateUserWithPersonHandler: IRequestHandler<CreateUserWithPersonCommand, Guid>
    {

        private readonly IPersonRepository _personRepository;
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;


        public CreateUserWithPersonHandler(IPersonRepository personRepository, IUserRepository userRepository, IPasswordHasher passwordHasher)
        {
            _personRepository = personRepository;
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }
        public async Task<Guid> Handle(CreateUserWithPersonCommand request, CancellationToken cancellationToken)
        {
            var persona = new Persona
            {
                Nombre = request.Data.Persona.Nombre,
                ApellidoPaterno = request.Data.Persona.ApellidoPaterno,
                ApellidoMaterno = request.Data.Persona.ApellidoMaterno,
                CorreoElectronico = request.Data.Persona.CorreoElectronico,
                FechaNacimiento = request.Data.Persona.FechaNacimiento,
                Telefono = request.Data.Persona.Telefono,
                Direccion = request.Data.Persona.Direccion,
                Ciudad = request.Data.Persona.Ciudad
            };

            bool userExists= await _userRepository.IfExistUserName(request.Data.User.NombreUsuario);

            if(userExists)
            {
                throw new Exception("El nombre de usuario ya existe.");
            }

            await _personRepository.AddAsync(persona);

            string hashedPassword = _passwordHasher.HashPassword(request.Data.User.Contrasena);

            var usuario = new User
            {
                NombreUsuario = request.Data.User.NombreUsuario,
                Contrasena = hashedPassword,
                Rol = request.Data.User.Rol,
                Persona = persona
            };

            await _userRepository.AddAsync(usuario);

            return usuario.IdUsuario;
        }
    
    }
}