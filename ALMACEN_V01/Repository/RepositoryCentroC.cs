using ALMACEN_V01.Data;
using ALMACEN_V01.Models.Dto.Request.CentroC;
using ALMACEN_V01.Models.Dto.Response.CentroC;
using ALMACEN_V01.Models.Entities.Catalogos;
using Microsoft.EntityFrameworkCore;

namespace ALMACEN_V01.Repository
{
    public class RepositoryCentroC
    {

        private readonly AlmacenSistemaContext _context;
        public RepositoryCentroC(AlmacenSistemaContext context)
        {
            _context = context;
        }


        //consultamos en la base
        public async Task<List<DtoCentroC>> GetCentroC()
        {
            return await _context.CentroDeCosto.Select(c => new DtoCentroC
            {
                Id=c.Id,
                Nombre = c.Nombre,
                Descripcion=c.Descripcion,
                Activo=c.Activo,
                

            }).ToListAsync();
        }


        //Guardamos
        public async Task SaveCentro(CentroDeCosto centroDeCosto)
        {
           _context.CentroDeCosto.Add(centroDeCosto);
           await _context.SaveChangesAsync();

        }


        //Actualizamos
        public async Task<bool> UpdateCentro(CentroCRequest centroCRequest)
        {
            var CentroId=  await _context.CentroDeCosto.FirstOrDefaultAsync(c=> c.Id== centroCRequest.Id);

            if (CentroId == null) 
            {
                return false;
            
            }

            CentroId.Nombre=centroCRequest.Nombre;
            CentroId.Descripcion=centroCRequest.Descripcion;
            CentroId.Activo=centroCRequest.Activo;
            CentroId.Usuario_modificacion_id = 1;
            CentroId.Fecha_modificacion=DateTime.Now;

            await _context.SaveChangesAsync();
            return true;
                
        }
    }
}
