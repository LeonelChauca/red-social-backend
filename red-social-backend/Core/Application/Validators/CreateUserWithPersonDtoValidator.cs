using FluentValidation;
using Core.Application.DTOs;
using Core.Application.UseCases.CreateUserWithPerson;


namespace Core.Application.Validators
{
    public class CreateUserWithPersonDtoValidator : AbstractValidator<CreateUserWithPersonCommand>
    {
        public CreateUserWithPersonDtoValidator()
        {
            RuleFor(x => x.Data.User).NotNull().SetValidator(new UserDtoValidator());
            RuleFor(x => x.Data.Persona).NotNull().SetValidator(new PersonaDtoValidator());
        }
        
    }
}