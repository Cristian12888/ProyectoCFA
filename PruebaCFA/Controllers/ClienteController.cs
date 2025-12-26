using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PruebaCFA.Models;
using PruebaCFA.Models.DTOs;
using PruebaCFA.Services;

namespace PruebaCFA.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class ClienteController : ControllerBase
    {

        private readonly PruebaCfaContext _dbpruebaCFAContext;
        private readonly ClienteService _ClienteService;

        public ClienteController(PruebaCfaContext dbpruebaContext, ClienteService clienteService)
        {
            _dbpruebaCFAContext = dbpruebaContext;
            _ClienteService = clienteService;
        }

        [HttpPost]
        [Route("InsertarCliente")]
        public async Task<IActionResult> InsertarCliente(ClienteDTO objeto)
        {
            try
            {
                var cliente = await _dbpruebaCFAContext.Clientes.FirstOrDefaultAsync(x => x.NumeroDocumento == objeto.NumeroDocumento);

                if (cliente == null)
                {
                    if (!_ClienteService.ValidarDocumentoPorEdad(objeto.TipoDocumento, objeto.FechaNacimiento, out var msg))
                    {
                        return StatusCode(StatusCodes.Status200OK, new { Mensaje = msg });
                    }
                    else
                    {
                        var clienteObjeto = new Cliente
                        {
                            TipoDocumento = objeto.TipoDocumento.ToUpper(),
                            NumeroDocumento = objeto.NumeroDocumento,
                            Nombres = objeto.Nombres,
                            Apellido1 = objeto.Apellido1,
                            Apellido2 = objeto.Apellido2,
                            Genero = objeto.Genero,
                            FechaNacimiento = objeto.FechaNacimiento,
                            Email = objeto.Email
                        };

                        await _dbpruebaCFAContext.Clientes.AddAsync(clienteObjeto);
                        await _dbpruebaCFAContext.SaveChangesAsync();

                        var direccionesObjeto = objeto.Direcciones
                       .Select(d => new Direccione
                       {
                           CodigoCliente = clienteObjeto.Codigo,
                           TipoDireccion = d.TipoDireccion,
                           Direccion = d.Direccion
                       }).ToList();

                        var telefonosObjeto = objeto.Telefonos
                       .Select(t => new Telefono
                       {
                           CodigoCliente = clienteObjeto.Codigo,
                           TipoTelefono = t.TipoTelefono,
                           Telefono1 = t.Telefono
                       }).ToList();


                        await _dbpruebaCFAContext.Direcciones.AddRangeAsync(direccionesObjeto);
                        await _dbpruebaCFAContext.SaveChangesAsync();

                        await _dbpruebaCFAContext.Telefonos.AddRangeAsync(telefonosObjeto);
                        await _dbpruebaCFAContext.SaveChangesAsync();

                        return StatusCode(StatusCodes.Status200OK, new { Mensaje = "Cliente Registrado" });
                    }
                }
                return StatusCode(StatusCodes.Status200OK, new { Mensaje = "El cliente ya existe" });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { Mensaje = ex.Message });
            }
        }

        //Consulta con procedimiento almacenado
        [HttpGet]
        [Route("ConsultarClientePorNombre/{nombre}")]
        public async Task<IActionResult> ConsultarClientePorNombre(string nombre)
        {
            try
            {
                var resultado = await _dbpruebaCFAContext
                .Set<ConsultarDatosClientes>()
                .FromSqlRaw(
                    "EXEC dbo.SP_CONSULTARCLIENTES @nombre",
                    new SqlParameter("@nombre", nombre)
                )
                .ToListAsync();

                return StatusCode(StatusCodes.Status200OK, new { Clientes = resultado });

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { Mensaje = ex.Message });
            }
        }

        //Consultas con LINQ
        [HttpGet]
        [Route("ConsultarClientesPorDocumento/{numeroDocumento}")]
        public async Task<IActionResult> ConsultarClientesPorDocumento([FromRoute] int numeroDocumento)
        {
            try
            {
                var clientes = await _dbpruebaCFAContext.Clientes
                    .Where(c => c.NumeroDocumento == numeroDocumento)
                    .OrderByDescending(c => c.NumeroDocumento)
                    .Select(c => new { c.NumeroDocumento, c.Nombres }).ToListAsync();

                if (clientes.Count == 0)
                {
                    return StatusCode(StatusCodes.Status404NotFound, new { Mensaje = "No se encontraron clientes con ese número de documento." });
                }
                return StatusCode(StatusCodes.Status200OK, new { Clientes = clientes });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { Mensaje = ex.Message });
            }
        }

        [HttpGet]
        [Route("ConsultarClientesPorFecha/{fechaInicial}/{fechaFinal}")]
        public async Task<IActionResult> ConsultarClientesPorFecha([FromRoute] DateTime fechaInicial,[FromRoute] DateTime fechaFinal)
        {
            try
            {
                if (fechaInicial > fechaFinal)
                {
                    return BadRequest(new{Mensaje = "La fecha inicial no puede ser mayor que la fecha final."});
                }

                var clientes = await _dbpruebaCFAContext.Clientes
                    .Where(c => c.FechaNacimiento >= fechaInicial &&
                                c.FechaNacimiento <= fechaFinal)
                    .OrderBy(c => c.FechaNacimiento)
                    .Select(c => new
                    {
                        FechaNacimiento = c.FechaNacimiento,
                        NombreCompleto = c.Nombres + " " + c.Apellido1
                    }).ToListAsync();

                if (clientes.Count == 0)
                {
                    return StatusCode(StatusCodes.Status404NotFound, new { Mensaje = "No se encontraron clientes en el rango de fechas proporcionado." });
                }

                return StatusCode(StatusCodes.Status200OK, new { Clientes = clientes });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,new { Mensaje = ex.Message });
            }
        }


        [HttpGet]
        [Route("ClientesConMasDeUnTelefono")]
        public async Task<IActionResult> ClientesConMasDeUnTelefono()
        {
            try
            {
                var clientes = await _dbpruebaCFAContext.Clientes
                    .Where(c => c.Telefonos.Count > 1)
                    .Select(c => new ClienteDTO
                    {
                        Nombres = c.Nombres,
                        Apellido1 = c.Apellido1,
                        Apellido2 = c.Apellido2,
                        Telefonos = c.Telefonos.Select(t => new TelefonoDTO
                        {
                            TipoTelefono = t.TipoTelefono,
                            Telefono = t.Telefono1
                        }).ToList()
                    })
                    .ToListAsync();

                var resultado = clientes.Select(c => new
                {
                    NombreCompleto = c.Nombres + " " + c.Apellido1,
                    CantidadTelefonos = c.Telefonos.Count
                }).ToList();

                if (resultado == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound, new { Mensaje = "No se encontraron clientes con más de un teléfono." });
                }

                return StatusCode(StatusCodes.Status200OK, new { Clientes = resultado });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { Mensaje = ex.Message });
            }
        }

        [HttpGet]
        [Route("ClientesConMasDeUnaDireccion")]
        public async Task<IActionResult> ClientesConMasDeUnaDireccion()
        {
            try
            {
                var direcciones = await _dbpruebaCFAContext.Clientes
                    .Where(c => c.Direcciones.Count > 1)
                    .Select(c => new
                    {
                        NombreCompleto = c.Nombres + " " + c.Apellido1,
                        PrimeraDireccion = c.Direcciones
                            .OrderBy(d => d.IdDireccion)
                            .Select(d => new DireccionDTO
                            {
                                TipoDireccion = d.TipoDireccion,
                                Direccion = d.Direccion
                            }).FirstOrDefault()
                    }).ToListAsync();

                if (direcciones.Count == 0)
                {
                    return StatusCode(StatusCodes.Status404NotFound, new { Mensaje = "No se encontraron clientes con más de una dirección" });
                }
                return StatusCode(StatusCodes.Status200OK, new { Clientes = direcciones });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { Mensaje = ex.Message });
            }
        }

        [HttpPut]
        [Route("ActualizarCliente/{NumeroDocumento}")]
        public async Task<IActionResult> ActulizarCliente([FromRoute] int NumeroDocumento, ListaClienteDTO objeto)
        {
            try
            {
                var cliente = await _dbpruebaCFAContext.Clientes.FirstOrDefaultAsync(x => x.NumeroDocumento == NumeroDocumento);

                if (cliente == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound, new { Mensaje = "El cliente no existe" });
                }

                if (!_ClienteService.ValidarDocumentoPorEdad(objeto.TipoDocumento, objeto.FechaNacimiento, out var msg))
                {
                    return StatusCode(StatusCodes.Status200OK, new { Mensaje = msg });
                }
                else
                {
                    cliente.TipoDocumento = objeto.TipoDocumento;
                    cliente.NumeroDocumento = objeto.NumeroDocumento;
                    cliente.FechaNacimiento = objeto.FechaNacimiento;

                    await _dbpruebaCFAContext.SaveChangesAsync();

                    return StatusCode(StatusCodes.Status200OK, new { mensaje = "Cliente Actulizado Correctamente" });
                }

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { Mensaje = ex.Message });
            }
        }

        [HttpPut]
        [Route("ActualizarDireccion/{NumeroDocumento}")]
        public async Task<IActionResult> ActualizarDireccion([FromRoute] int NumeroDocumento, [FromBody] ListaDireccionDTO objeto)
        {
            try
            {
                var cliente = await _dbpruebaCFAContext.Clientes.Include(c => c.Direcciones).FirstOrDefaultAsync(x => x.NumeroDocumento == NumeroDocumento);

                if (cliente == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound, new { Mensaje = "El cliente no existe" });
                }

                objeto.Direcciones.ForEach(t =>
                {
                    var telefonoExistente = cliente.Direcciones.FirstOrDefault(x => x.TipoDireccion == t.TipoDireccion);

                    if (telefonoExistente != null)
                    {
                        telefonoExistente.Direccion = t.Direccion;
                    }
                });

                await _dbpruebaCFAContext.SaveChangesAsync();

                return StatusCode(StatusCodes.Status200OK, new { Mensaje = "Teléfonos actualizados correctamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { Mensaje = ex.Message });
            }

        }

        [HttpPut]
        [Route("ActualizarTelefono/{NumeroDocumento}")]
        public async Task<IActionResult> ActualizarTelefono([FromRoute] int NumeroDocumento, [FromBody] ListaTelefonosDTO objeto)
        {
            try
            {
                var cliente = await _dbpruebaCFAContext.Clientes.Include(c => c.Telefonos).FirstOrDefaultAsync(x => x.NumeroDocumento == NumeroDocumento);

                if (cliente == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound,  new { Mensaje = "El cliente no existe" });
                }

                objeto.Telefonos.ForEach(t =>
                {
                    var telefonoExistente = cliente.Telefonos.FirstOrDefault(x => x.TipoTelefono == t.TipoTelefono);

                    if (telefonoExistente != null)
                    {
                        telefonoExistente.Telefono1 = t.Telefono;
                    }
                });

                await _dbpruebaCFAContext.SaveChangesAsync();

                return StatusCode(StatusCodes.Status200OK, new { Mensaje = "Teléfonos actualizados correctamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { Mensaje = ex.Message });
            }

        }

        [HttpDelete]
        [Route("EliminarCliente/{NumeroDocumento}")]
        public async Task<IActionResult> EliminarCliente([FromRoute] int NumeroDocumento)
        {
            try
            {
                var cliente = await _dbpruebaCFAContext.Clientes.Include(x => x.Direcciones).Include(x => x.Telefonos).FirstOrDefaultAsync(x => x.NumeroDocumento == NumeroDocumento);

                if (cliente == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound, new { Mensaje = "Cliente no encontrado" });
                }

                _dbpruebaCFAContext.Direcciones.RemoveRange(cliente.Direcciones);
                _dbpruebaCFAContext.Telefonos.RemoveRange(cliente.Telefonos);

                _dbpruebaCFAContext.Clientes.Remove(cliente);

                await _dbpruebaCFAContext.SaveChangesAsync();

                return StatusCode(StatusCodes.Status200OK, new { Mensaje = "Cliente eliminado correctamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { Mensaje = ex.Message });
            }
        }


        [HttpDelete]
        [Route("EliminarDirecciones/{NumeroDocumento}")]
        public async Task<IActionResult> EliminarDirecciones([FromRoute] int NumeroDocumento, ListaDireccionDTO objeto)
        {
            try
            {
                var cliente = await _dbpruebaCFAContext.Clientes.Include(c => c.Direcciones).FirstOrDefaultAsync(x => x.NumeroDocumento == NumeroDocumento);

                if (cliente == null)
                {
                    return NotFound(new { Mensaje = "El cliente no existe" });

                }

                var direccionesAEliminar = cliente.Direcciones.Where(d => objeto.Direcciones.Any(dd => dd.TipoDireccion == d.TipoDireccion)).ToList();

                if (!direccionesAEliminar.Any())
                {
                    return NotFound(new { Mensaje = "No se encontraron las direcciones para eliminar" });

                }

                _dbpruebaCFAContext.Direcciones.RemoveRange(direccionesAEliminar);
                await _dbpruebaCFAContext.SaveChangesAsync();

                return StatusCode(StatusCodes.Status200OK, (new { Mensaje = "Direcciones eliminadas correctamente" }));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { Mensaje = ex.Message });
            }
        }

        [HttpDelete]
        [Route("EliminarTelefono/{NumeroDocumento}")]
        public async Task<IActionResult> EliminarTelefono([FromRoute] int NumeroDocumento, ListaTelefonosDTO objeto)
        {
            try
            {

                var cliente = await _dbpruebaCFAContext.Clientes.Include(c => c.Telefonos).FirstOrDefaultAsync(x => x.NumeroDocumento == NumeroDocumento);

                if (cliente == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound, new { Mensaje = "El cliente no existe" });
                }

                var telefonosAEliminar = cliente.Telefonos.Where(t => objeto.Telefonos.Any(tt => tt.TipoTelefono == t.TipoTelefono)).ToList();

                if (!telefonosAEliminar.Any())
                {
                    return StatusCode(StatusCodes.Status404NotFound, new { Mensaje = "No se encontraron los teléfonos para eliminar" });
                }

                _dbpruebaCFAContext.Telefonos.RemoveRange(telefonosAEliminar);

                await _dbpruebaCFAContext.SaveChangesAsync();

                return StatusCode(StatusCodes.Status200OK, new { Mensaje = "Teléfonos eliminados correctamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { Mensaje = ex.Message });
            }
        }

        

    }
}
