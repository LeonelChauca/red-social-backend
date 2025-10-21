using red_social_backend.Core.Application.DTOs.User;

namespace red_social_backend.Core.Application.DTOs.Person
{
    public class PersonDto
    {
        public int? IdPersona { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string ApellidoPaterno { get; set; } = string.Empty;
        public string ApellidoMaterno { get; set; } = string.Empty;
        public string CorreoElectronico { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }

        public string Telefono { get; set; } = string.Empty;

        public string Direccion { get; set; } = string.Empty;
        public string Ciudad { get; set; } = string.Empty;
        public UserDto? User { get; set; }
    }
}
