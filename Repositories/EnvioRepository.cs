using EnvioProductos.API.Models;
using Microsoft.Identity.Client;

namespace EnvioProductos.API.Repositories
{
    public class EnvioRepository : IEnvioRepository
    {
        private readonly EnvioProductosDBContext _context;

        public EnvioRepository(EnvioProductosDBContext context)
        {
            _context = context;
        }

        public bool ActualizarEstadoEnvio(int id, string nuevoEstado)
        {
            var envioActualizar = _context.Envios.Find(id);

            if (envioActualizar != null)
            {
                envioActualizar.Estado = nuevoEstado;
                return _context.SaveChanges() > 0;
            }

            return false;
        }

        public bool CancelarEnvio(int id)
        {
            var envioCancelar = _context.Envios.Find(id);

            if (envioCancelar != null)
            {
                envioCancelar.Estado = "Cancelado";
                return _context.SaveChanges() > 0;   
            }

            return false;
        }

        public List<Envio> GetEnviosConFiltros(string? direccion, string? estado)
        {
            var enviosConFiltro = _context.Envios.ToList();

            if (direccion != null)
            {
                enviosConFiltro = _context.Envios.Where(x => x.DireccionDestino == direccion).ToList();
            }
            if (estado != null)
            {
                enviosConFiltro = _context.Envios.Where(x => x.Estado == estado).ToList();
            }

            return enviosConFiltro;
        }
    }
}
