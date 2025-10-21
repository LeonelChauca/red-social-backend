using System.Text.Json.Serialization;

namespace red_social_backend.Core.Application.DTOs.User
{
    public class CreateUserDto
    {
        public string NombreUsuario { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;

    }
}
