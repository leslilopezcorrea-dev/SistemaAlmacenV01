using ALMACEN_V01.Data;
using ALMACEN_V01.Models.Entities.Movimientos;

namespace ALMACEN_V01.Repository
{
    public class RepositoryDetalleEntrada
    {
        private readonly AlmacenSistemaContext _context;

        public RepositoryDetalleEntrada(AlmacenSistemaContext context)
        {
            _context = context;
        }
       /* public async Task SaveDetalle(DetalleEntrada detalleEntrada)
        {
            await _context.AddAsync(detalleEntrada);
        }*/
    }
}
