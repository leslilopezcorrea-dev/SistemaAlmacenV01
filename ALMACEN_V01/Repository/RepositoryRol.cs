using ALMACEN_V01.Data;
using ALMACEN_V01.Models.Dto.Response;
using Microsoft.EntityFrameworkCore;

namespace ALMACEN_V01.Repository
{
    public class RepositoryRol
    {
        private readonly AlmacenSistemaContext _context;
        public RepositoryRol(AlmacenSistemaContext context)
        {
            _context = context;
        }

        public async Task< List<DropDownDto>> GetDropRol()
        {
            var roles = _context.Rols.Select(r => new DropDownDto
            {
                Value= r.Id.ToString(),
                Text=r.Nombre
            }).ToListAsync();

            return await roles;
        }
    }
}
