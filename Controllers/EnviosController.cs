using Microsoft.AspNetCore.Mvc;
using EnvioProductos.API.Services;
using EnvioProductos.API.DTOs;

namespace EnvioProductos.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnviosController : ControllerBase
    {
        // TODO: Los estudiantes deben inyectar el servicio aquí
        private readonly IEnvioService _envioService;

        // TODO: Los estudiantes deben implementar el constructor
        public EnviosController(IEnvioService envioService)
        {
            _envioService = envioService;
        }

        [HttpGet]
        public IActionResult GetEnvios([FromQuery] string? direccion = null, [FromQuery] string? estado = null)
        {
            // TODO: Implementar filtros por dirección y estado
            // Ejemplo de implementación:
            var envios = _envioService.GetEnviosConFiltros(direccion, estado);
            try
            {
                return Ok(envios);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = "Error interno del servidor" });
            }
        }

        [HttpDelete("{id}")]
        public IActionResult CancelarEnvio(int id)
        {
            var envioCancelado = _envioService.CancelarEnvio(id);
            
            try
            {
                return Ok(envioCancelado);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = "Error interno del servidor" });
            }
        }        
        
        [HttpPut("ActualizarEstado")]
        public IActionResult ActualizarEnvio(int id, string nuevoEstado)
        {
            var envioActualizado= _envioService.ActualizarEstadoEnvio(id, nuevoEstado);
            
            try
            {
                return Ok(envioActualizado);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = "Error interno del servidor" });
            }
        }
    }
}