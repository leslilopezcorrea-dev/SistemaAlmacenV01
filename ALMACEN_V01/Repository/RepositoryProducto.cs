using ALMACEN_V01.Data;
using ALMACEN_V01.Models.Dto.Request.Producto;
using ALMACEN_V01.Models.Dto.Response;
using ALMACEN_V01.Models.Dto.Response.Producto;
using ALMACEN_V01.Models.Entities.Catalogos;
using Microsoft.EntityFrameworkCore;

namespace ALMACEN_V01.Repository
{
    public class RepositoryProducto
    {

        private readonly AlmacenSistemaContext _context;
        

        public RepositoryProducto (AlmacenSistemaContext context)
        {
            _context = context;
            
        }

        public async Task<List<DtoProducto>> GetProducto()
        {
           return  await _context.Producto.Select(p => new DtoProducto
            {
                Id= p.Id,
                Nombre= p.Nombre,
                Codigo= p.Codigo,
                UnidadMedida= p.UnidadMedida,
                CategoriaId= p.CategoriaId,
                Categoria=p.Categoria.Nombre,
                TipoInventarioId= p.TipoInventarioId,
                TipoInventario=p.TipoInventario.Nombre,
                Activo= p.Activo,   

                

            }).ToListAsync();
        }


        public async Task SaveProducto(Producto producto)
        {
            _context.Producto.Add(producto);
            await _context.SaveChangesAsync();

        }

        public async Task<bool> UpdateProducto(ProductoRequest productoRequest)
        {
            var ProductoId = await _context.Producto.FirstOrDefaultAsync(p => p.Id == productoRequest.Id);

           if (ProductoId == null) 
            {return false;
            }

           ProductoId.Nombre= productoRequest.Nombre;
           ProductoId.Codigo= productoRequest.Codigo;
           ProductoId.UnidadMedida=productoRequest.UnidadMedida;
           ProductoId.CategoriaId= productoRequest.CategoriaId;
           ProductoId.TipoInventarioId= productoRequest.TipoInventarioId;
           ProductoId.Activo= productoRequest.Activo;
           ProductoId.Usuario_modificacion_id = 1;
           ProductoId.Fecha_modificacion=DateTime.Now;

            await _context.SaveChangesAsync();
            return true;    

        }














       


    }
}
