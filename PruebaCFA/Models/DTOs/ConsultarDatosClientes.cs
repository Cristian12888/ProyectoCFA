using Microsoft.EntityFrameworkCore;

namespace PruebaCFA.Models.DTOs
{
    [Keyless]
    public class ConsultarDatosClientes
    {
        public string Codigo { get; set; }
        public string TipoDocumento { get; set; }
        public string NumeroDocumento { get; set; }
        public string Nombres { get; set; }
        public string Apellido1 { get; set; }
        public string Apellido2 { get; set; }
        public string Genero { get; set; }
        public string FechaNacimiento { get; set; }
        public string Email { get; set; }
        public string TelefonoMovil { get; set; }
        public string TelefonoCasa { get; set; }
        public string DireccionCasa { get; set; }
        public string DirccionTrabajo { get; set; }
    }
}
