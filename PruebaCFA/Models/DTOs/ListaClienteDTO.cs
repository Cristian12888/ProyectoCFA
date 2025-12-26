using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PruebaCFA.Models.DTOs
{
    public class ListaClienteDTO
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
        

        public DateTime FechaNacimiento { get; set; }
    }
}
