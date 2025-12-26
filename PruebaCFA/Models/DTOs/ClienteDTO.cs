using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PruebaCFA.Models.DTOs
{
    public class ClienteDTO
    {
        [Required]
        [RegularExpression(
        "(?i)^(cc|ti|rc)$",
        ErrorMessage =
        "Tipo de documento inválido. Tipos de documento válidos: " +
        "CC (Cédula de ciudadanía), " +
        "TI (Tarjeta de identidad) o " +
        "RC (Registro civil)."
        )]
        [DefaultValue("string")]
        public string TipoDocumento { get; set; } = null!;

        public int NumeroDocumento { get; set; }
        [Required(ErrorMessage = "El campo Nombres es obligatorio.")]
        public string Nombres { get; set; } = null!;
        [Required(ErrorMessage = "El campo Apellido1 es obligatorio.")]
        public string Apellido1 { get; set; } = null!;

        public string? Apellido2 { get; set; }
        [Required]
        [RegularExpression(
        "(?i)^(f|m)$",
        ErrorMessage =
        "Tipo de genero inválido. Tipos de genero válidos: " +
        "F (Femenino), " +
        "M (Masculino)"
        )]
        [DefaultValue("string")]
        public string Genero { get; set; } = null!;

        public DateTime FechaNacimiento { get; set; }

        [RegularExpression(
        @"^[\w\.-]+@[\w\.-]+\.\w+$",
        ErrorMessage = "El correo no tiene un formato válido")]
        [DefaultValue("string")]
        public string Email { get; set; } = null!;

        public virtual ICollection<DireccionDTO> Direcciones { get; set; } = new List<DireccionDTO>();

        public virtual ICollection<TelefonoDTO> Telefonos { get; set; } = new List<TelefonoDTO>();

    }
}
