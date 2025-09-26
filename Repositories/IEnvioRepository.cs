using EnvioProductos.API.Models;

namespace EnvioProductos.API.Repositories
{
    /// <summary>
    /// Interfaz para el repositorio de Envios
    /// Los estudiantes deben implementar esta interfaz
    /// </summary>
    public interface IEnvioRepository
    {
        // TODO: Implementar método para consultar envíos con filtros
        List<Envio> GetEnviosConFiltros(string? direccion, string? estado);

        // TODO: Implementar método para obtener envío por ID
        bool CancelarEnvio(int id);

        // TODO: Implementar método para actualizar estado
        bool ActualizarEstadoEnvio(int id, string nuevoEstado);
    }
}