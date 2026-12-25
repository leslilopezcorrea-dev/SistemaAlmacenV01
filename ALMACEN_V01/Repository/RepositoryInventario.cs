using ALMACEN_V01.Data;
using ALMACEN_V01.Models.Dto.Response;
using ALMACEN_V01.Models.Dto.Response.Inventario;
using ALMACEN_V01.Models.Entities.Catalogos;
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


        //traemos los datos de la Base de datos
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

        //traemos los datos que colocamos en las kpis
        public async Task<DtoInventarioKpis> GetInventarioKpis()
        {
            return await _context.Inventario
                .GroupBy(i => 1)
                .Select(g => new DtoInventarioKpis
                {
                    ImporteTotal = g.Sum(i => i.Importe),

                    ContarProductos = g.Count(),

                    PiezasMinimas = g.Count(i =>
                        i.Cantidad > 0 && i.Cantidad <= 5),

                    PiezasAgotadas = g.Count(i =>
                        i.Cantidad == 0)
                })
                .FirstOrDefaultAsync() ?? new DtoInventarioKpis();
        }


        //traemos los datos para llenar un modal por ubicacion.
        public async Task<List<DtoExistenciaUbicacion>> GetInventarioDetalles(int productoId,int? ubicacionId)
        {
            // Obtener detalles de entrada
            var detalles = await _context.DetalleEntrada
                .Where(d => d.ProductoId == productoId &&
                    (!ubicacionId.HasValue || d.UbicacionId == ubicacionId.Value))
                .Select(d => new
                {
                    d.Producto.Nombre,
                    d.Id,
                    d.ProductoId,
                    d.UbicacionId,
                    d.Ubicacion.Nivel,
                    d.Ubicacion.Estante,
                    d.Cantidad,
                    d.PrecioUnitario,
                    NoFactura = d.Entrada.NoFactura
                })
                .ToListAsync();

            // Obtener salidas agrupadas por detalle de entrada
            var salidas = await _context.DetalleSalida
                .Where(ds => ds.ProductoId == productoId)
                .GroupBy(ds => ds.DetalleEntradaId)
                .Select(g => new
                {
                    DetalleEntradaId = g.Key,
                    CantidadSalida = g.Sum(ds => ds.Cantidad)
                })
                .ToListAsync();

            // Calcular existencias disponibles
            var existencias = detalles.Select(d =>
            {
                var cantidadSalida = salidas
                    .Where(s => s.DetalleEntradaId == d.Id)
                    .Select(s => s.CantidadSalida)
                    .FirstOrDefault();

                return new
                {
                    d.Nombre,
                    d.ProductoId,
                    d.UbicacionId,
                    d.Nivel,
                    d.Estante,
                    d.NoFactura,
                    Disponible = d.Cantidad - cantidadSalida,
                    d.PrecioUnitario
                };
            })
            .Where(d => d.Disponible > 0)
            .ToList();

            // Agrupar por ubicación
            var inventario = existencias
                .GroupBy(d => new
                {
                    d.UbicacionId,
                    d.Nivel,
                    d.Estante
                })
                .Select(g => new DtoExistenciaUbicacion
                {
                    Producto=g.First().Nombre,
                    ProductoId = productoId,
                    Ubicacion = $"{g.Key.Nivel}-{g.Key.Estante}",
                    UbicacionId= g.First().UbicacionId,
                    Cantidad = g.Sum(d => d.Disponible),
                    Importe = g.Sum(d => d.Disponible * d.PrecioUnitario),
                    Entradas = g.Select(d => d.NoFactura)
                          .Distinct()
                        .Count()

                })
                .ToList();

            return inventario;
        }


        //Calculamos el año inicial
        public async Task<int> GetAnioInicialKardex(int productoId)
        {
            var primeraEntrada = await _context.DetalleEntrada
                .Where(d => d.ProductoId == productoId)
                .Select(d => (DateTime?)d.Entrada.Fecha)
                .MinAsync();

            var primeraSalida = await _context.DetalleSalida
                .Where(d => d.ProductoId == productoId)
                .Select(d => (DateTime?)d.Salida.Fecha)
                .MinAsync();

            var fechas = new[] { primeraEntrada, primeraSalida }
                .Where(f => f.HasValue)
                .Select(f => f.Value)
                .ToList();

            if (!fechas.Any())
                return DateTime.Now.Year;

            return fechas.Min().Year;
        }


        //Traemos los datos para llenar el modal Kardex
        public async Task<DtoKardexResultado> GetKardex(int productoId,int? mes,int? anio,int? ubicacionId)
        {
            // Obtener la última entrada
            var ultimaEntrada = await _context.DetalleEntrada
                .Where(d => d.ProductoId == productoId &&
                    (!ubicacionId.HasValue || d.UbicacionId == ubicacionId.Value))
                .MaxAsync(d => (DateTime?)d.Entrada.Fecha);

            //Obtener la última salida
            var ultimaSalida = await _context.DetalleSalida
                .Where(d => d.ProductoId == productoId &&
                    (!ubicacionId.HasValue || d.UbicacionId == ubicacionId.Value))
                .MaxAsync(d => (DateTime?)d.Salida.Fecha);

            // Determinar la fecha del último movimiento
            DateTime? ultimaFecha = null;

            if (ultimaEntrada.HasValue && ultimaSalida.HasValue)
            {
                ultimaFecha = ultimaEntrada > ultimaSalida
                    ? ultimaEntrada
                    : ultimaSalida;
            }
            else
            {
                ultimaFecha = ultimaEntrada ?? ultimaSalida;
            }

            // Si no existen movimientos
            if (!ultimaFecha.HasValue)
            {
                return new DtoKardexResultado
                {
                    Mes = mes ?? DateTime.Now.Month,
                    Anio = anio ?? DateTime.Now.Year,
                    Movimientos = new List<DtoKardexProducto>()
                };
            }

            // Determinar el mes y año de consulta
            int mesConsulta = mes ?? ultimaFecha.Value.Month;
            int anioConsulta = anio ?? ultimaFecha.Value.Year;

            if (mesConsulta < 1 || mesConsulta > 12)
                throw new ArgumentException("El mes seleccionado no es válido.");

            var fechaInicio = new DateTime(anioConsulta, mesConsulta, 1);
            var fechaFin = fechaInicio.AddMonths(1);

            //Calcular el saldo inicial
            var totalEntradas = await _context.DetalleEntrada
                .Where(d => d.ProductoId == productoId &&
                    d.Entrada.Fecha < fechaInicio &&
                    (!ubicacionId.HasValue || d.UbicacionId == ubicacionId.Value))
                .SumAsync(d => (decimal?)d.Cantidad) ?? 0;

            var totalSalidas = await _context.DetalleSalida
                .Where(d => d.ProductoId == productoId &&
                    d.Salida.Fecha < fechaInicio &&
                    (!ubicacionId.HasValue || d.UbicacionId == ubicacionId.Value))
                .SumAsync(d => (decimal?)d.Cantidad) ?? 0;

            decimal existenciaInicial = totalEntradas - totalSalidas;

            // Consultar las entradas del periodo
            var entradas = await _context.DetalleEntrada
                .Where(d => d.ProductoId == productoId &&
                    d.Entrada.Fecha >= fechaInicio &&
                    d.Entrada.Fecha < fechaFin &&
                    (!ubicacionId.HasValue || d.UbicacionId == ubicacionId.Value))
                .Select(d => new DtoKardexProducto
                {
                    Fecha = d.Entrada.Fecha,
                    TipoMovimiento = "Entrada",
                    Referencia = d.Entrada.NoFactura,
                    Ubicacion = $"{d.Ubicacion.Nivel}-{d.Ubicacion.Estante}",
                    Entrada = d.Cantidad,
                    Salida = 0,
                    PrecioUnitario = d.PrecioUnitario,
                    Importe = d.Cantidad * d.PrecioUnitario
                })
                .ToListAsync();

            // Consultar las salidas del periodo
            var salidas = await _context.DetalleSalida
                .Where(d => d.ProductoId == productoId &&
                    d.Salida.Fecha >= fechaInicio &&
                    d.Salida.Fecha < fechaFin &&
                    (!ubicacionId.HasValue || d.UbicacionId == ubicacionId.Value))
                .Select(d => new DtoKardexProducto
                {
                    Fecha = d.Salida.Fecha,
                    TipoMovimiento = "Salida",
                    Referencia = $"SAL-{d.Salida.Id}",
                    Ubicacion = $"{d.Ubicacion.Nivel}-{d.Ubicacion.Estante}",
                    Entrada = 0,
                    Salida = d.Cantidad,
                    PrecioUnitario = d.DetalleEntrada.PrecioUnitario,
                    Importe = d.Cantidad * d.DetalleEntrada.PrecioUnitario
                })
                .ToListAsync();

            // Unir y ordenar los movimientos
            var movimientos = entradas
                .Concat(salidas)
                .OrderBy(m => m.Fecha)
                .ThenBy(m => m.TipoMovimiento == "Entrada" ? 0 : 1)
                .ToList();

            //Crear el Kardex con el saldo inicial
            var kardex = new List<DtoKardexProducto>();

            kardex.Add(new DtoKardexProducto
            {
                Fecha = fechaInicio,
                TipoMovimiento = "Saldo inicial",
                Referencia = "-",
                Ubicacion = ubicacionId.HasValue ? "Ubicación seleccionada" : "Todas",
                Entrada = 0,
                Salida = 0,
                PrecioUnitario = 0,
                Importe = 0,
                Existencia = existenciaInicial
            });

            // Calcular la existencia acumulada
            decimal existencia = existenciaInicial;

            foreach (var movimiento in movimientos)
            {
                existencia += movimiento.Entrada;
                existencia -= movimiento.Salida;

                movimiento.Existencia = existencia;

                kardex.Add(movimiento);
            }

            // Devolver el resultado completo
            return new DtoKardexResultado
            {
                Mes = mesConsulta,
                Anio = anioConsulta,
                Movimientos = kardex
            };
        }

        //Ultimo modal donde se hace un resumen de las entradas de x producto
        public async Task<List<DtoDetalleEntradas>> GetDetalleEntradas(int productoId, int ubicacionId)
        {
            // Obtener las salidas agrupadas por DetalleEntradaId
            var salidas = await _context.DetalleSalida
                .Where(d => d.ProductoId == productoId)
                .GroupBy(d => d.DetalleEntradaId)
                .Select(g => new
                {
                    DetalleEntradaId = g.Key,
                    CantidadSalida = g.Sum(s => s.Cantidad)
                })
                .ToListAsync();

            // Obtener las entradas del producto en la ubicación seleccionada
            var entradas = await _context.DetalleEntrada
                .Where(d => d.ProductoId == productoId &&
                            d.UbicacionId == ubicacionId)
                .Select(p => new
                {
                    
                    p.Id,
                    Factura = p.Entrada.NoFactura,
                    Fecha = p.Entrada.Fecha,
                    p.Cantidad,
                    p.PrecioUnitario
                })
                .ToListAsync();

            // Calcular la cantidad disponible de cada entrada
            var resultado = entradas.Select(p =>
            {
                var cantidadSalida = salidas
                    .Where(s => s.DetalleEntradaId == p.Id)
                    .Select(s => s.CantidadSalida)
                    .FirstOrDefault();

                var disponible = p.Cantidad - cantidadSalida;
               

                return new DtoDetalleEntradas
                {
                    
                   
                    Factura = p.Factura,
                    Fecha = p.Fecha,
                    Cantidad = p.Cantidad,
                    Disponible = disponible,
                    PrecioUnitario = p.PrecioUnitario,
                    Importe = disponible * p.PrecioUnitario
                };
            })
            .Where(p => p.Disponible > 0)
            .ToList();

            return resultado;
        }


        //Metodos auxiliares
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


                InventarioStock stock = new InventarioStock()
                {


                    ProductoId = detalleEntrada.ProductoId,
                    Cantidad = detalleEntrada.Cantidad,
                    Importe = detalleEntrada.Cantidad * detalleEntrada.PrecioUnitario,
                    FechaActualizacion = DateTime.Now,
                    UsuarioActualizacionId = 1,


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



        //Drop
        public async Task<List<DropDownDto>> GetUbicacion()
        {
            return await _context.Ubicacion.Where(a=>a.Activa!=false).Select(u => new DropDownDto
            {
                Text = $"{u.Nivel}-{u.Estante}",
                Value = u.Id.ToString(),

            }).ToListAsync();
        }

    }
}
