using red_social_backend.Core.Application.DTOs.Person;
using red_social_backend.Core.Domain.Entities;

namespace red_social_backend.Core.Application.DTOs.Auth
{
    public class ResponseLoginDto
    {
        public PersonDto Persona { get; set; } = new PersonDto();
        public string AccessToken { get; set; } = string.Empty;
        public RefreshToken? RefreshToken { get; set; }
    }
}
