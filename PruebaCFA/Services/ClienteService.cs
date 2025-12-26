namespace PruebaCFA.Services
{
    public class ClienteService
    {
        public bool ValidarDocumentoPorEdad(string tipoDocumento, DateTime fechaNacimiento, out string msg)
        {
			try
			{
				var dia = DateTime.Today;
				var edad = dia.Year - fechaNacimiento.Year;
                if ( fechaNacimiento > dia.AddYears(-edad))
                {
                    edad--;
                }

                if ((edad >= 0 && edad <= 7 && tipoDocumento != "RC") || (edad >= 8 && edad <= 17 && tipoDocumento != "TI") || (edad >= 18 && tipoDocumento != "CC"))
                {
                    msg = $"El tipo de documento '{tipoDocumento}' no es válido para la fecha de nacimiento {fechaNacimiento}";
                    return false;
                }

                msg = "";
                return true;
            }
			catch (Exception ex)
			{
                msg = ex.Message;
                return false;
			}
        }
    }
}
