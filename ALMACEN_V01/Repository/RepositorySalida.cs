using ALMACEN_V01.Data;
using ALMACEN_V01.Models.Dto.Response;
using ALMACEN_V01.Models.Dto.Response.Salida;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace ALMACEN_V01.Repository
{
    public class RepositorySalida
    {

        private readonly AlmacenSistemaContext _context;

        public RepositorySalida(AlmacenSistemaContext context)
        {
            _context = context;
        }


        public async Task<List<DtoSalida>> GetSalida()
        {
            return await _context.Salida.Select(salida => new DtoSalida
            {
                Id= salida.Id,
                Fecha= salida.Fecha,
                ReceptorId= salida.ReceptorId,
                Receptor=salida.Receptor.Nombre,
                Descripcion= salida.Descripcion,





            }).ToListAsync();

        }

        public async Task<DtoSalidasDetalles?> GetSalidaDetalle(int id)
        {
            return await _context.Salida.Where(x => x.Id == id).Select(s => new DtoSalidasDetalles
            {
                Id= s.Id,
                Fecha=s.Fecha,
               ReceptorId= s.ReceptorId,
               Receptor=s.Receptor.Nombre,
               Descripcion= s.Descripcion,
               Detalles= s.DetalleSalidas.Select(d=> new DtoSDetalles
               {
                   Id= d.Id,
                   ProductoId= d.ProductoId,
                   Producto=d.Producto.Nombre,
                   SalidaId= s.Id,
                   EntradaId= d.EntradaId,
                   Entrada=d.Entrada.NoFactura,
                   Cantidad= d.Cantidad,
                   PrecioUnitario= d.PrecioUnitario,
                   UbicacionId= d.UbicacionId,
                   Ubicacion= $"{d.Ubicacion.Nivel}-{d.Ubicacion.Estante}",
                   MaquinaId= d.MaquinaId,
                   Maquina= $"{d.Maquina.Modelo}-{d.Maquina.NoEconomico}",
                   CentroId= d.CentroId,
                   Centro=d.Centro.Nombre,




               }).ToList(),

            }).FirstOrDefaultAsync();
        }



        public async Task<List<DtoEntradaSeleccionada>> DropEntradaSelect(int productoId)
        {
            return await _context.DetalleEntrada.Where(d=> d.ProductoId== productoId).Select(e=>
            new DtoEntradaSeleccionada
            {
                Id= e.EntradaId,
                Fecha=e.Entrada.Fecha,
                Producto=e.Producto.Nombre,
                ProductoId=e.ProductoId,
                Ubicacion=$"{e.Ubicacion.Nivel}-{e.Ubicacion.Estante}",
                UbicacionId=e.UbicacionId,
                Proveedor=e.Entrada.Proveedor.Nombre, 
                ProveedorId=e.Entrada.ProveedorId,
                Precio= e.PrecioUnitario,
                Disponible=e.Cantidad,

            }).ToListAsync();
        }





        public async Task<List<DropDownDto>>GetDropReceptor()
        {
            return await _context.Receptor.Select(p => new DropDownDto
            {
               
                Text=p.Nombre,
                Value = p.Id.ToString(),

            }).ToListAsync();
        }

        public async Task<List<DropDownDto>> GetDropMaquina()
        {
            return await _context.Maquina.Select(m => new DropDownDto
            {

                Text =$"{m.Modelo}-{m.NoEconomico}" ,
                Value = m.Id.ToString(),

            }).ToListAsync();
        }

        public async Task<List<DropDownDto>> GetDropCentro()
        {
            return await _context.CentroDeCosto.Select(c => new DropDownDto
            {

                Text =c.Nombre,
                Value = c.Id.ToString(),

            }).ToListAsync();
        }

        public async Task<List<DropDownDto>> GetDropUbicacion()
        {
            return await _context.Ubicacion.Select(u => new DropDownDto
            {

                Text = $"{u.Nivel}-{u.Estante}",
                Value = u.Id.ToString(),

            }).ToListAsync();
        }



        public async Task<List<DropDownDto>> GetDropProducto()
        {
            return await _context.Producto.Select(p => new DropDownDto
            {

                Text = p.Nombre,
                Value = p.Id.ToString(),

            }).ToListAsync();
        }
    }
}
