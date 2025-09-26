using EnvioProductos.API.Models;
using EnvioProductos.API.Repositories;

namespace EnvioProductos.API.Services
{
    public class EnvioService : IEnvioService
    {
        public readonly IEnvioRepository _repository;

        public EnvioService(IEnvioRepository repository)
        {
            _repository = repository;
        }
        public bool ActualizarEstadoEnvio(int id, string nuevoEstado)
        {
            return _repository.ActualizarEstadoEnvio(id, nuevoEstado);
        }

        public bool CancelarEnvio(int id)
        {
            return _repository.CancelarEnvio(id);
        }

        public List<Envio> GetEnviosConFiltros(string? direccion, string? estado)
        {
            return _repository.GetEnviosConFiltros(direccion, estado);
        }
    }
}
