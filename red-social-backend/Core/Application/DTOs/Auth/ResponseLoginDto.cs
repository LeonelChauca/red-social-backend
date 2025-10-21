using red_social_backend.Core.Application.DTOs.Person;

namespace red_social_backend.Core.Application.DTOs.Auth
{
    public class ResponseLoginDto
    {
        public PersonDto Persona { get; set; } = new PersonDto();
    }
}
