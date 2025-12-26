using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PruebaCFA.Models.DTOs
{
    public class TelefonoDTO
    {
        public string TipoTelefono { get; set; } = null!;

        [RegularExpression(@"^\d+$", ErrorMessage = "El teléfono solo puede contener números")]
        public long Telefono { get; set; }

    }
}
