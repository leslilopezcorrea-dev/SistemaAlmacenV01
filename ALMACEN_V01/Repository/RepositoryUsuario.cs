using ALMACEN_V01.Data;

namespace ALMACEN_V01.Repository
{
    public class RepositoryUsuario
    {

        private readonly AlmacenSistemaContext _context;
        public RepositoryUsuario(AlmacenSistemaContext context)
        {
            _context = context;
        }
    }
}
