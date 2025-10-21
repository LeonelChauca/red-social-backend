using FluentValidation;
using red_social_backend.Core.Application.DTOs.User;

namespace Core.Application.Validators
{
    public class UserDtoValidator : AbstractValidator<CreateUserDto>
    {
        public UserDtoValidator()
        {
            RuleFor(x => x.NombreUsuario)
                .NotEmpty().WithMessage("El nombre de usuario es obligatorio.");

            RuleFor(x => x.Contrasena)
                .NotEmpty().WithMessage("La contraseña es obligatoria.")
                .MinimumLength(6).WithMessage("La contraseña debe tener al menos 6 caracteres.");

            RuleFor(x => x.Rol)
                .NotEmpty().WithMessage("El rol es obligatorio.")
                .Must(rol => rol == "Admin" || rol == "User")
                .WithMessage("El rol debe ser 'Admin' o 'User'.");
        }
    }
}