using red_social_backend.Core.Application.DTOs.Person;
using red_social_backend.Core.Application.DTOs.User;

namespace Core.Application.DTOs
{
    public class CreateUserWithPersonDto
    {
        public CreateUserDto User { get; set; } = new CreateUserDto();
        public CreatePersonDto Persona { get; set; } = new CreatePersonDto();
    }
}