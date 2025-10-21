using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace red_social_backend.Core.Domain.Entities
{
    [Table("persona")]
    public class Persona
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_persona")]
        public int IdPersona { get; set; }
        
        [Column("nombre")]
        public string Nombre { get; set; }= string.Empty;
        [Column("apellido_paterno")]
        public string ApellidoPaterno { get; set; } = string.Empty;
        [Column("apellido_materno")]
        public string ApellidoMaterno { get; set; } = string.Empty;

        [Column("fecha_nacimiento")]
        public DateTime FechaNacimiento { get; set; }

        [Column("correo_electronico")]
        public string CorreoElectronico { get; set; } = string.Empty;

        [Column("telefono")]
        public string Telefono { get; set; } = string.Empty;

        [Column("direccion")]
        public string Direccion { get; set; } = string.Empty;

        [Column("ciudad")]
        public string Ciudad { get; set; } = string.Empty;

        public User? User { get; set; }
    }
}
