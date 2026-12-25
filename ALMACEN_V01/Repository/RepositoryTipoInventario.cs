using ALMACEN_V01.Data;
using ALMACEN_V01.Models.Dto.Request.TipoInventario;
using ALMACEN_V01.Models.Dto.Response;
using ALMACEN_V01.Models.Dto.Response.TipoInventario;
using ALMACEN_V01.Models.Entities.Catalogos;
using Microsoft.EntityFrameworkCore;

namespace ALMACEN_V01.Repository
{
    public class RepositoryTipoInventario
    {

        private readonly AlmacenSistemaContext _context;
        public RepositoryTipoInventario(AlmacenSistemaContext context)
        {
            _context= context;  
        }

        //traemos los datos de la base
        public async Task<List<DtoTipoInventario>>GetTipoInventario()
        {
            return await _context.TipoInventario.Select(t => new DtoTipoInventario
            {
                Id= t.Id,
                Nombre= t.Nombre,
                Descripcion= t.Descripcion,
                Activo= t.Activo,   

            }).ToListAsync();
        }

        //Guardamos
        public async Task<bool> SaveTipoInventario(TipoInventarioRequest tipoInventarioRequest)
        {
            var EsUnique= await _context.TipoInventario.AnyAsync(n=> n.Nombre==tipoInventarioRequest.Nombre);

            if(EsUnique)
            {
                return false;
            }


            TipoInventario tipoInventario = new TipoInventario()
            {
                Nombre = tipoInventarioRequest.Nombre,
                Descripcion = tipoInventarioRequest.Descripcion,
                Activo = tipoInventarioRequest.Activo,
                Usuario_creacion_id = 1,
                Fecha_creacion = DateTime.Now,

            };
            _context.TipoInventario.Add(tipoInventario);
             await _context.SaveChangesAsync();
            return true;
        }


        //Guardamos cambios
        public async Task<bool> UpdateTipoInventario(TipoInventarioRequest tipoInventarioRequest)
        {
            var TipoIventarioId = await _context.TipoInventario.FirstOrDefaultAsync(t => t.Id == tipoInventarioRequest.Id);

            if(TipoIventarioId == null)
            {
                return false;
            }


            TipoIventarioId.Nombre = tipoInventarioRequest.Nombre;
            TipoIventarioId.Descripcion = tipoInventarioRequest.Descripcion;
            TipoIventarioId.Activo = tipoInventarioRequest.Activo;
            TipoIventarioId.Usuario_modificacion_id = 1;
            TipoIventarioId.Fecha_modificacion= DateTime.Now;

            await _context.SaveChangesAsync();
            return true;
        }



        //Drops
        public async Task<List<DropDownDto>> GetDropInventario()
        {
            return await _context.TipoInventario.Where(a=>a.Activo!=false).Select(t=> new DropDownDto
            {
                Value=t.Id.ToString(),
                Text=t.Nombre,
            }).ToListAsync();
        }




    }
}
