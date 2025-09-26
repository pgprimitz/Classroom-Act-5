using EnvioProductos.API.DTOs;
using EnvioProductos.API.Models;

namespace EnvioProductos.API.Services
{
    /// <summary>
    /// Interfaz para el servicio de Envios
    /// Los estudiantes deben implementar esta interfaz
    /// </summary>
    public interface IEnvioService
    {
        // TODO: Implementar método para consultar envíos con filtros
        List<Envio> GetEnviosConFiltros(string? direccion, string? estado);

        // TODO: Implementar método para obtener envío por ID
        bool CancelarEnvio(int id);

        // TODO: Implementar método para actualizar estado
        bool ActualizarEstadoEnvio(int id, string nuevoEstado);
    }

}