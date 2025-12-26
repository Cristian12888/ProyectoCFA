using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PruebaCFA.Models.DTOs
{
    public class UsuarioDTO
    {
        [Required(ErrorMessage = "El campo Nombres es obligatorio.")]
        public string Nombre { get; set; }
        [RegularExpression(@"^[\w\.-]+@[\w\.-]+\.\w+$",
        ErrorMessage = "El correo no tiene un formato válido")]
        [DefaultValue("string")]
        public string Correo { get; set; }
        public string Clave { get; set; }
    }
}
