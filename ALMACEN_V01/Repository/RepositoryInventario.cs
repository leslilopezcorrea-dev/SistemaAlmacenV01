using ALMACEN_V01.Data;
using ALMACEN_V01.Models.Dto.Response.Inventario;
using ALMACEN_V01.Models.Entities.Inventario;
using ALMACEN_V01.Models.Entities.Movimientos;
using Microsoft.EntityFrameworkCore;

namespace ALMACEN_V01.Repository
{
    public class RepositoryInventario
    {

        private readonly AlmacenSistemaContext _context;

        public RepositoryInventario(AlmacenSistemaContext context)
        {
            _context = context;

        }

        public async Task<List<DtoInventario>>GetInventario()
        {
            return await _context.Inventario.Select(i=> new DtoInventario
            {
                Id= i.Id,
                ProductoId= i.ProductoId,
                Producto=i.Producto.Nombre,
                Cantidad=i.Cantidad,
                Importe=i.Importe,
            }).ToListAsync();
        }




        public void RestarStock(DetalleSalida detalleSalida, InventarioStock inventario)
        {

         //Restamos la cantidad al inventario
            inventario.Cantidad -= detalleSalida.Cantidad;


            //Restamos tambien el total que importa el detalle salida
            inventario.Importe -=
                detalleSalida.Cantidad * detalleSalida.PrecioUnitario;

            inventario.FechaActualizacion = DateTime.Now;
            inventario.UsuarioActualizacionId = 1;

            

        }



        public async Task SumarStock(DetalleEntrada detalleEntrada)
        {
            //Buscamos el producto para ver si existe en inventario
            var inventario = await _context.Inventario
            .FirstOrDefaultAsync(i => i.ProductoId == detalleEntrada.ProductoId);

            //Si no existe lo agregamos a inventario
                if (inventario == null)
            {
               

                InventarioStock stock= new InventarioStock()
                {
                    

                    ProductoId= detalleEntrada.ProductoId,
                    Cantidad= detalleEntrada.Cantidad,
                    Importe= detalleEntrada.Cantidad* detalleEntrada.PrecioUnitario,
                    FechaActualizacion=DateTime.Now,
                    UsuarioActualizacionId=1,
                   

                };

                _context.Inventario.Add(stock);

                return;

            }




            // Si ya existe inventario acumulamos
            inventario.Cantidad += detalleEntrada.Cantidad;

            inventario.Importe +=
                detalleEntrada.Cantidad * detalleEntrada.PrecioUnitario;

            inventario.FechaActualizacion = DateTime.Now;
            inventario.UsuarioActualizacionId = 1;

          
        }
    }
}
