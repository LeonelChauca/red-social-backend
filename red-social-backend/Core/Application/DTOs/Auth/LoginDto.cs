using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace red_social_backend.Core.Application.DTOs.Auth
{

    public class LoginDto
    {
        [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
        public string NombreUsuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        public string Contrasena { get; set; } = string.Empty;
    }
}
