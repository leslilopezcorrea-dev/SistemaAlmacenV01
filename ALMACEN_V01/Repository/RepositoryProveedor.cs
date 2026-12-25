using ALMACEN_V01.Data;
using ALMACEN_V01.Models.Dto.Request.Proveedor;
using ALMACEN_V01.Models.Dto.Response.Proveedor;
using ALMACEN_V01.Models.Entities.Catalogos;
using Microsoft.EntityFrameworkCore;

namespace ALMACEN_V01.Repository
{
    public class RepositoryProveedor
    {
        private readonly AlmacenSistemaContext _context;

        public RepositoryProveedor(AlmacenSistemaContext context)
        {
            _context = context;

        }


        //Traemos los datos de la base de datos
        public async Task<List<DtoProveedor>> GetProveedor()
        {
           return await _context.Proveedor.Select(p => new DtoProveedor
            {
                Id=p.Id,
                Nombre=p.Nombre,
                Telefono=p.Telefono,
                Direccion=p.Direccion,
                Activo=p.Activo,


            }).ToListAsync();
        }

        //Guardamos
        public async Task SaveProveedor(Proveedor proveedor)
        {
            _context.Proveedor.Add(proveedor);
            await _context.SaveChangesAsync();

        }

        //Guardamos cambios
        public async Task<bool> UpdateProveedor(ProveedorRequest proveedorRequest)
        {
            var ProveedorId = await _context.Proveedor.FirstOrDefaultAsync(p=> p.Id == proveedorRequest.Id);

            if (ProveedorId == null) 
            {

                return false;
            }


            ProveedorId.Nombre=proveedorRequest.Nombre;
            ProveedorId.Telefono=proveedorRequest.Telefono;
            ProveedorId.Direccion=proveedorRequest.Direccion;
            ProveedorId.Activo=proveedorRequest.Activo;
            ProveedorId.Usuario_modificacion_id = 1;
            ProveedorId.Fecha_modificacion = DateTime.Now;


            await _context.SaveChangesAsync();
            return true;

                
        }


    }
}
