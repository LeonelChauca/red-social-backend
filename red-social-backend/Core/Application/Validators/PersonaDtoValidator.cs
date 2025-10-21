using FluentValidation;
using red_social_backend.Core.Application.DTOs.Person;

namespace Core.Application.Validators
{
    public class PersonaDtoValidator: AbstractValidator<CreatePersonDto>
    {
        
        public PersonaDtoValidator()
        {
            RuleFor(x => x.Nombre).NotEmpty().WithMessage("El nombre es obligatorio.");
            RuleFor(x => x.ApellidoPaterno).NotEmpty().WithMessage("El apellido paterno es obligatorio.");
            RuleFor(x => x.ApellidoMaterno).NotEmpty().WithMessage("El apellido materno es obligatorio.");
            RuleFor(x => x.CorreoElectronico)
                .NotEmpty().WithMessage("El correo electrónico es obligatorio.")
                .EmailAddress().WithMessage("El correo electrónico no es válido.");
            RuleFor(x => x.FechaNacimiento)
                .NotEmpty().WithMessage("La fecha de nacimiento es obligatoria.");
            RuleFor(x => x.Telefono).NotEmpty().WithMessage("El teléfono es obligatorio.");
            RuleFor(x => x.Direccion).NotEmpty().WithMessage("La dirección es obligatoria.");
            RuleFor(x => x.Ciudad).NotEmpty().WithMessage("La ciudad es obligatoria.");
        }
    }
}