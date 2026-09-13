using ALMACEN_V01.Data;
using ALMACEN_V01.Models.Dto.Response;
using ALMACEN_V01.Models.Dto.Response.Entrada;
using ALMACEN_V01.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ALMACEN_V01.Repository
{
    public class RepositoryEntrada
    {

        private readonly AlmacenSistemaContext _context;

        public RepositoryEntrada(AlmacenSistemaContext context)
        {
            _context = context; 
        }

        public async Task<List<DtoEntrada>>GetEntrada()
        {
            return await _context.Entrada.Select(e => new DtoEntrada
            {
                Id= e.Id,
                Fecha = e.Fecha,
                ProveedorId = e.ProveedorId,
                Proveedor=e.Proveedor.Nombre,
                NoFactura = e.NoFactura,
                Notas= e.Notas,


            }).ToListAsync();
        }


        public async Task<DtoEntradaDetalles?> GetEntradaDetalle(int id)
        {


            return await _context.Entrada.Where(x=>x.Id==id).Select(e =>  new DtoEntradaDetalles
            {
              Id= e.Id,
              Fecha=e.Fecha,
              ProveedorId=e.ProveedorId,
              Proveedor=e.Proveedor.Nombre,
              NoFactura=e.NoFactura,
              Notas=e.Notas,
              Detalles=e.DetalleEntradas.Select(d=> new DtoDetalles
              {
                  Id= d.Id,
                  ProductoId= d.ProductoId,
                  Producto=d.Producto.Nombre,
                  Cantidad=d.Cantidad,
                  PrecioUnitario=d.PrecioUnitario,
                  UbicacionId=d.UbicacionId,
                  Ubicacion=  $"{ d.Ubicacion.Estante }-{d.Ubicacion.Nivel}"
                 

              }).ToList(),



            }).FirstOrDefaultAsync();
        }





        public async Task SaveEntrada(Entrada entrada)
        {
            await _context.AddAsync(entrada);
            await _context.SaveChangesAsync();
        }


        public async Task<List<DropDownDto>> GetProveedor()
        {
            return await _context.Proveedor.Select(p => new DropDownDto
            {
                Text=p.Nombre,
                Value=p.Id.ToString(),

            }).ToListAsync();
        }

        public async Task<List<DropDownDto>> GetUbicacion()
        {
            return await _context.Ubicacion.Select(u=> new DropDownDto
            {
                Text = $"{u.Nivel}-{u.Estante}",
                Value = u.Id.ToString(),

            }).ToListAsync();
        }


        public async Task<List<DropDownDto>> GetProducto()
        {
            return await _context.Producto.Select(p => new DropDownDto
            {
                Text = p.Nombre,
                Value = p.Id.ToString(),

            }).ToListAsync();
        }
    }
}
