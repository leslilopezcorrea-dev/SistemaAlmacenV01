using ALMACEN_V01.Data;
using ALMACEN_V01.Models.Dto.Request.Entrada;
using ALMACEN_V01.Models.Dto.Response;
using ALMACEN_V01.Models.Dto.Response.Entrada;
using ALMACEN_V01.Models.Entities.Movimientos;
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


            return await _context.Entrada.Where(x => x.Id == id).Select(e => new DtoEntradaDetalles
            {
                Id = e.Id,
                Fecha = e.Fecha,
                ProveedorId = e.ProveedorId,
                Proveedor = e.Proveedor.Nombre,
                NoFactura = e.NoFactura,
                Notas = e.Notas,
                Detalles = e.DetalleEntradas.Select(d => new DtoDetalles
                {
                    Id = d.Id,
                    EntradaId = e.Id,
                    ProductoId = d.ProductoId,
                    Producto = d.Producto.Nombre,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario,
                    UbicacionId = d.UbicacionId,
                    Ubicacion = $"{d.Ubicacion.Nivel}-{d.Ubicacion.Estante}"


                }).ToList(),



            }).FirstOrDefaultAsync();
        }





        public async Task SaveEntrada(Entrada entrada)
        {
             _context.Add(entrada);
            await _context.SaveChangesAsync();
        }


        public async Task<bool> UpdateEntrada(EntradaRequest entradaRequest)
        {
            var IdActualizar = await _context.Entrada
         .Include(e => e.DetalleEntradas)
         .FirstOrDefaultAsync(e => e.Id == entradaRequest.Id);

            if (IdActualizar == null)
            {
                return false;
            }

            IdActualizar.Fecha = entradaRequest.Fecha;
            IdActualizar.ProveedorId = entradaRequest.ProveedorId;
            IdActualizar.NoFactura = entradaRequest.NoFactura;
            IdActualizar.Notas = entradaRequest.Notas;
            IdActualizar.Usuario_modificacion_id = 1;
            IdActualizar.Fecha_modificacion = DateTime.Now;

            //NUEVA ENTRADA
            foreach(var detalle in entradaRequest.DetalleEntradas)
            {
                if(detalle.Id==0)
                {
                    IdActualizar.DetalleEntradas.Add(new DetalleEntrada
                    {
                        ProductoId = detalle.ProductoId,
                        Cantidad = detalle.Cantidad,
                        PrecioUnitario = detalle.PrecioUnitario,
                        UbicacionId = detalle.UbicacionId,

                        Usuario_modificacion_id = 1,
                        Fecha_modificacion = DateTime.Now

                    });
                    continue;
                }


                //EDITAMOS ENTRADA EXISTENTE
                var detalleBD = IdActualizar.DetalleEntradas.FirstOrDefault(d => d.Id == detalle.Id);

                if(detalleBD!=null)
                {
                    detalleBD.ProductoId = detalle.ProductoId;
                    detalleBD.Cantidad = detalle.Cantidad;
                    detalleBD.PrecioUnitario = detalle.PrecioUnitario;
                    detalleBD.UbicacionId = detalle.UbicacionId;

                    detalleBD.Usuario_modificacion_id = 1;
                    detalleBD.Fecha_modificacion = DateTime.Now;
                }
            }





           
            await _context.SaveChangesAsync();

            return true;
        }


        public async Task<bool>DeleteDetalle(EntradaRequest entradaRequest)
        {
            var entrada = await _context.Entrada
         .Include(e => e.DetalleEntradas)
         .FirstOrDefaultAsync(e => e.Id == entradaRequest.Id);

            if (entrada == null)
            {
                return false;
            }

            
            foreach ( var detalleEliminados in entradaRequest.IdEliminados)
            {
                foreach(var detalleBD in entrada.DetalleEntradas)
                {
                    if(detalleEliminados==detalleBD.Id)
                    {
                        
                        _context.Remove(detalleBD);

                    }
                }
               
            }
            await _context.SaveChangesAsync();
            return true;

        }


        public async Task<bool> DeleteEntrada(int id)
        {

            var EliminarEntrada = await _context.Entrada.FirstOrDefaultAsync(e => e.Id == id); 

            if(EliminarEntrada == null)
            {
                return false;
            }
            _context.Remove(EliminarEntrada);
            await _context.SaveChangesAsync();
            return true;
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
