using ALMACEN_V01.Data;
using ALMACEN_V01.Models.Dto.Response;

namespace ALMACEN_V01.Repository
{
    public class RepositoryRol
    {
        private readonly AlmacenSistemaContext _context;
        public RepositoryRol(AlmacenSistemaContext context)
        {
            _context = context;
        }

        public List<DropDownDto> GetDropRol()
        {
            var roles = _context.Rols.Select(r => new DropDownDto
            {
                Value= r.Id.ToString(),
                Text=r.Nombre
            }).ToList();

            return roles;
        }
    }
}
