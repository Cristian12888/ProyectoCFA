using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PruebaCFA.Custom;
using PruebaCFA.Models;
using PruebaCFA.Models.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace PruebaCFA.Controllers
{
    [Route("api/[controller]")]
    [AllowAnonymous]
    [ApiController]
    public class AccesoController : ControllerBase
    {
        private readonly PruebaCfaContext _dbpruebaContext;
        private readonly Utilidades _Utilidades;
        public AccesoController(PruebaCfaContext dbpruebaCFAContext, Utilidades Utilidades)
        {
            _dbpruebaContext = dbpruebaCFAContext;
            _Utilidades = Utilidades;
        }

        [HttpPost]
        [Route("Registrarse")]
        public async Task<IActionResult> Registrarse(UsuarioDTO objeto)
        {
            var modeloUsuario = new Usuario
            {
                Nombre = objeto.Nombre,
                Correo = objeto.Correo,
                Clave = _Utilidades.GenerarSHA256(objeto.Clave)
            };

            await _dbpruebaContext.Usuarios.AddAsync(modeloUsuario);
            await _dbpruebaContext.SaveChangesAsync();

            if (modeloUsuario.IdUsuario != 0)
                return StatusCode(StatusCodes.Status200OK, new { isSuccess = true });
            else
                return StatusCode(StatusCodes.Status200OK, new { isSuccess = false });
        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login(LoginDTO objeto)
        {
            var usuarioEncontrado = await _dbpruebaContext.Usuarios.Where(x => x.Correo == objeto.Correo && x.Clave == _Utilidades.GenerarSHA256(objeto.Clave)).FirstOrDefaultAsync();

            if (usuarioEncontrado == null)
                return StatusCode(StatusCodes.Status200OK, new { isSuccess = false, token = "" });
            else
                return StatusCode(StatusCodes.Status200OK, new { isSuccess = true, token = _Utilidades.GenerarJWT(usuarioEncontrado) });
        }

    }
}
