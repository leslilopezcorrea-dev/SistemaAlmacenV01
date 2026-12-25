using ALMACEN_V01.Data;
using ALMACEN_V01.Models.Dto.Request.Receptor;
using ALMACEN_V01.Models.Dto.Response.Receptor;
using ALMACEN_V01.Models.Entities.Catalogos;
using Microsoft.EntityFrameworkCore;

namespace ALMACEN_V01.Repository
{
    public class RepositoryReceptor
    {
        private readonly AlmacenSistemaContext _context;

        public RepositoryReceptor(AlmacenSistemaContext context)
        {
            _context = context;
        }

        //traemos los datos de la base
        public async Task<List<DtoReceptor>> GetReceptor()
        {
            return await _context.Receptor.Select(r => new DtoReceptor
            {
                Id = r.Id,
                Nombre = r.Nombre,
                Area= r.Area,
                Activo= r.Activo,

            }).ToListAsync();
        }

        //Guardamos
        public async Task SaveReceptor(Receptor receptor)
        {
            _context.Receptor.Add(receptor);
            await _context.SaveChangesAsync();
        }

        //Guardamos cambios 
        public async Task<bool> UpdateReceptor(ReceptorRequest receptorRequest)
        {
            var ReceptorId = await _context.Receptor.FirstOrDefaultAsync(r => r.Id == receptorRequest.Id);

            if (ReceptorId == null)
            {
                return false;

            }

            ReceptorId.Nombre = receptorRequest.Nombre;
            ReceptorId.Area = receptorRequest.Area;
            ReceptorId.Activo = receptorRequest.Activo;
            ReceptorId.Usuario_modificacion_id = 1;
            ReceptorId.Fecha_modificacion = DateTime.Now;

            await _context.SaveChangesAsync();
            return true;
        
             
        }
    }
}
