using ALMACEN_V01.Data;
using ALMACEN_V01.Models.Dto.Request.Ubicacion;
using ALMACEN_V01.Models.Dto.Response.Ubicacion;
using ALMACEN_V01.Models.Entities.Catalogos;
using Microsoft.EntityFrameworkCore;

namespace ALMACEN_V01.Repository
{
    public class RepositoryUbicacion
    {
        private readonly AlmacenSistemaContext _context;
        public RepositoryUbicacion (AlmacenSistemaContext context)
        {
            _context = context;
        }

        //Traemos los datos de la base
        public async Task<List<DtoUbicacion>>GetUbicacion()
        {
            return await _context.Ubicacion.Select(u => new DtoUbicacion
            {
                Id= u.Id,
                Estante= u.Estante,
                Nivel= u.Nivel,
                Descripcion= u.Descripcion,
                Activa= u.Activa,

            }).ToListAsync();
        }

        //Guardamos
        public async Task SaveUbicacion(Ubicacion ubicacion)
        {
            _context.Add(ubicacion);
            await _context.SaveChangesAsync();  

        }

        //Guardamos cambios
        public async Task<bool> UpdateUbicacion(UbicacionRequest ubicacionRequest)
        {
            var UbicacionId= await _context.Ubicacion.FirstOrDefaultAsync(u=> u.Id== ubicacionRequest.Id);

            if (UbicacionId == null) 
            {
            
            return false;
            }

            UbicacionId.Estante = ubicacionRequest.Estante;
            UbicacionId.Nivel= ubicacionRequest.Nivel;
            UbicacionId.Descripcion= ubicacionRequest.Descripcion;
            UbicacionId.Activa= ubicacionRequest.Activa;

            await _context.SaveChangesAsync();  
            return true;    
        }
    }
}
