using ALMACEN_V01.Data;
using ALMACEN_V01.Models;
using ALMACEN_V01.Models.Dto.Request.Entrada;
using ALMACEN_V01.Models.Dto.Response;
using ALMACEN_V01.Models.Dto.Response.Entrada;
using ALMACEN_V01.Models.Entities.Inventario;
using ALMACEN_V01.Models.Entities.Movimientos;
using Microsoft.EntityFrameworkCore;

namespace ALMACEN_V01.Repository
{
    public class RepositoryEntrada
    {

        private readonly AlmacenSistemaContext _context;

        private readonly RepositoryInventario _repositoryInventario;

        public RepositoryEntrada(AlmacenSistemaContext context, RepositoryInventario repositoryInventario)
        {
            _context = context;
            _repositoryInventario = repositoryInventario;
        }


        //Obtenemos las entradad
        public async Task<List<DtoEntrada>> GetEntrada(DateTime? fechaInicial, DateTime? fechaFinal,int? proveedorId)
        {
            var query = _context.Entrada.AsQueryable();

            // Si no se proporciona un rango, mostrar el mes actual
            if (!fechaInicial.HasValue && !fechaFinal.HasValue)
            {
                var hoy = DateTime.Today;
                var primerDiaMes = new DateTime(hoy.Year, hoy.Month, 1);
                var primerDiaMesSiguiente = primerDiaMes.AddMonths(1);

                query = query.Where(e =>
                    e.Fecha >= primerDiaMes &&
                    e.Fecha < primerDiaMesSiguiente);
            }
            else if (fechaInicial.HasValue && fechaFinal.HasValue)
            {
                // Aplicar rango de fechas completo
                var fechaLimite = fechaFinal.Value.Date.AddDays(1);

                query = query.Where(e =>
                    e.Fecha >= fechaInicial.Value.Date &&
                    e.Fecha < fechaLimite);
            }

            // Filtrar por proveedor si se seleccionó uno
            // Si es null, se consultan todos
            if (proveedorId.HasValue)
            {
                query = query.Where(e => e.ProveedorId == proveedorId.Value);
            }

            return await query
                .OrderByDescending(e => e.Fecha)
                .Select(e => new DtoEntrada
                {
                    Id = e.Id,
                    Fecha = e.Fecha,
                    ProveedorId = e.ProveedorId,
                    Proveedor = e.Proveedor.Nombre,
                    NoFactura = e.NoFactura,
                    Notas = e.Notas
                })
                .ToListAsync();
        }


        //Usamos este GET para traer una entrada con sus detalles (la usamos al darle click al boton editar)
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




        //Guardamos la transaccion SaveEntrada
        public async Task<OperacionResponse> SaveEntrada(Entrada entrada)
        {
            //Iniciamos transaccion
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Agregar la entrada y sus detalles
                _context.Add(entrada);

                //Recorremos los detalles de la entrada
                foreach (var detalle in entrada.DetalleEntradas)
                {

                    //Sumar el inventario
                    await _repositoryInventario.SumarStock(detalle);


                }
                //Guardamos 
                await _context.SaveChangesAsync();
                //Confirmar la transacción
                await transaction.CommitAsync();
                return new OperacionResponse
                {
                    Exito = true,
                    Mensaje = "La entrada se registró correctamente."
                };
            }
            catch(Exception ex)
            {
                await transaction.RollbackAsync();
                return new OperacionResponse
                {
                    Exito = false,
                    Mensaje = ex.Message
                };
            }
        }

        //METODO UPDATE

        public async Task<OperacionResponse> UpdateEntrada(EntradaRequest entradaRequest)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
               
                // BUSCAR ENTRADA Y SUS DETALLES
               

                var IdActualizar = await _context.Entrada
                    .Include(e => e.DetalleEntradas)
                    .FirstOrDefaultAsync(e => e.Id == entradaRequest.Id);

                if (IdActualizar == null)
                {
                    await transaction.RollbackAsync();

                    return new OperacionResponse
                    {
                        Exito = false,
                        Mensaje = "No se encontró la entrada que deseas actualizar."
                    };
                }

                if (entradaRequest.DetalleEntradas == null)
                {
                    await transaction.RollbackAsync();

                    return new OperacionResponse
                    {
                        Exito = false,
                        Mensaje = "No se recibieron los detalles de la entrada."
                    };
                }

                
                //  DETECTAR CAMBIOS EN LA CABECERA
               

                bool cambiosEntrada =
                    IdActualizar.Fecha != entradaRequest.Fecha ||
                    IdActualizar.ProveedorId != entradaRequest.ProveedorId ||
                    IdActualizar.NoFactura != entradaRequest.NoFactura ||
                    IdActualizar.Notas != entradaRequest.Notas;

                if (cambiosEntrada)
                {
                    IdActualizar.Fecha = entradaRequest.Fecha;
                    IdActualizar.ProveedorId = entradaRequest.ProveedorId;
                    IdActualizar.NoFactura = entradaRequest.NoFactura;
                    IdActualizar.Notas = entradaRequest.Notas;

                    IdActualizar.Usuario_modificacion_id = 1;
                    IdActualizar.Fecha_modificacion = DateTime.Now;
                }

               
                // RECORRER LOS DETALLES RECIBIDOS
                

                foreach (var detalle in entradaRequest.DetalleEntradas)
                {
                    
                    // AGREGAR UN DETALLE NUEVO
                  

                    if (detalle.Id == 0)
                    {
                        if (detalle.Cantidad <= 0)
                        {
                            await transaction.RollbackAsync();

                            return new OperacionResponse
                            {
                                Exito = false,
                                Mensaje = "La cantidad del nuevo detalle debe ser mayor que cero."
                            };
                        }

                        if (detalle.PrecioUnitario < 0)
                        {
                            await transaction.RollbackAsync();

                            return new OperacionResponse
                            {
                                Exito = false,
                                Mensaje = "El precio unitario no puede ser negativo."
                            };
                        }

                        var detalleNuevo = new DetalleEntrada
                        {
                            ProductoId = detalle.ProductoId,
                            Cantidad = detalle.Cantidad,
                            PrecioUnitario = detalle.PrecioUnitario,
                            UbicacionId = detalle.UbicacionId,

                            Usuario_creacion_id = 1,
                            Fecha_creacion = DateTime.Now
                        };

                        // Agregar detalle a la entrada
                        IdActualizar.DetalleEntradas.Add(detalleNuevo);

                        // Actualizar inventario
                        bool actualizado = await AjustarInventarioEntrada(
                            detalle.ProductoId,
                            detalle.Cantidad,
                            detalle.Cantidad * detalle.PrecioUnitario
                        );

                        if (!actualizado)
                        {
                            await transaction.RollbackAsync();

                            return new OperacionResponse
                            {
                                Exito = false,
                                Mensaje = "No se pudo actualizar el inventario del nuevo detalle."
                            };
                        }

                        continue;
                    }

                    
                    //  BUSCAR DETALLE EXISTENTE
                   

                    var detalleBD = IdActualizar.DetalleEntradas
                        .FirstOrDefault(d => d.Id == detalle.Id);

                    if (detalleBD == null)
                    {
                        await transaction.RollbackAsync();

                        return new OperacionResponse
                        {
                            Exito = false,
                            Mensaje = "No se encontró uno de los detalles que deseas actualizar."
                        };
                    }

                    // No permitir cambiar el producto
                    if (detalleBD.ProductoId != detalle.ProductoId)
                    {
                        await transaction.RollbackAsync();

                        return new OperacionResponse
                        {
                            Exito = false,
                            Mensaje = "No puedes cambiar el producto de un detalle de entrada existente."
                        };
                    }

                    if (detalle.Cantidad <= 0)
                    {
                        await transaction.RollbackAsync();

                        return new OperacionResponse
                        {
                            Exito = false,
                            Mensaje = "La cantidad debe ser mayor que cero."
                        };
                    }

                    if (detalle.PrecioUnitario < 0)
                    {
                        await transaction.RollbackAsync();

                        return new OperacionResponse
                        {
                            Exito = false,
                            Mensaje = "El precio unitario no puede ser negativo."
                        };
                    }

                  
                    //  DETECTAR CAMBIOS EN EL DETALLE
                    

                    bool cambiosDetalle =
                        detalleBD.Cantidad != detalle.Cantidad ||
                        detalleBD.PrecioUnitario != detalle.PrecioUnitario ||
                        detalleBD.UbicacionId != detalle.UbicacionId;

                    if (!cambiosDetalle)
                        continue;

                   
                    //  CONSULTAR CANTIDAD DESPACHADA
                   

                    decimal cantidadDespachada = await _context.DetalleSalida
                        .Where(ds => ds.DetalleEntradaId == detalleBD.Id)
                        .SumAsync(ds => (decimal?)ds.Cantidad) ?? 0;

                    // No permitir reducir la entrada por debajo
                    // de la cantidad que ya fue despachada
                    if (detalle.Cantidad < cantidadDespachada)
                    {
                        await transaction.RollbackAsync();

                        return new OperacionResponse
                        {
                            Exito = false,
                            Mensaje = $"No puedes establecer una cantidad menor a {cantidadDespachada}, porque esa cantidad ya fue despachada."
                        };
                    }

                    
                    // CALCULAR EXISTENCIAS DISPONIBLES
                   

                    decimal cantidadDisponibleAnterior =
                        detalleBD.Cantidad - cantidadDespachada;

                    decimal cantidadDisponibleNueva =
                        detalle.Cantidad - cantidadDespachada;

                    
                    //CALCULAR DIFERENCIAS DE INVENTARIO
                   

                    decimal diferenciaCantidad =
                        detalle.Cantidad - detalleBD.Cantidad;

                    decimal importeAnterior =
                        cantidadDisponibleAnterior * detalleBD.PrecioUnitario;

                    decimal importeNuevo =
                        cantidadDisponibleNueva * detalle.PrecioUnitario;

                    decimal diferenciaImporte =
                        importeNuevo - importeAnterior;

                   
                    // ACTUALIZAR INVENTARIO
                   

                    bool actualizadoDetalle = await AjustarInventarioEntrada(
                        detalleBD.ProductoId,
                        diferenciaCantidad,
                        diferenciaImporte
                    );

                    if (!actualizadoDetalle)
                    {
                        await transaction.RollbackAsync();

                        return new OperacionResponse
                        {
                            Exito = false,
                            Mensaje = "No se pudo actualizar el inventario del detalle modificado."
                        };
                    }

                    
                    //ACTUALIZAR DATOS DEL DETALLE
                  

                    detalleBD.Cantidad = detalle.Cantidad;
                    detalleBD.PrecioUnitario = detalle.PrecioUnitario;
                    detalleBD.UbicacionId = detalle.UbicacionId;

                    detalleBD.Usuario_modificacion_id = 1;
                    detalleBD.Fecha_modificacion = DateTime.Now;
                }

                
                // GUARDAR CAMBIOS
                

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new OperacionResponse
                {
                    Exito = true,
                    Mensaje = "La entrada se actualizó correctamente."
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                return new OperacionResponse
                {
                    Exito = false,
                    Mensaje = "Ocurrió un error al actualizar la entrada: " + ex.Message
                };
            }
        }




        //METODO DELETE DETALLES ENTRADA

        public async Task<bool> DeleteDetalle(EntradaRequest entradaRequest)
        {
            // Buscamos la entrada y sus detalles
            var entrada = await _context.Entrada
                .Include(e => e.DetalleEntradas)
                .FirstOrDefaultAsync(e => e.Id == entradaRequest.Id);

            if (entrada == null)
                return false;

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // Recorremos los IDs que se eliminaron en el frontend
                foreach (var idEliminado in entradaRequest.IdEliminados)
                {
                    // Buscamos el detalle específico
                    var detalleBD = entrada.DetalleEntradas
                        .FirstOrDefault(d => d.Id == idEliminado);

                    if (detalleBD == null)
                        continue;

                    // Verificamos si el detalle tiene salidas
                    bool tieneSalidas = await _context.Salida
                        .SelectMany(s => s.DetalleSalidas)
                        .AnyAsync(ds => ds.DetalleEntradaId == detalleBD.Id);

                    if (tieneSalidas)
                    {
                        await transaction.RollbackAsync();
                        return false;
                    }

                    // Restamos cantidad e importe del inventario
                    bool actualizado = await AjustarInventarioEntrada(
                        detalleBD.ProductoId,
                        -detalleBD.Cantidad,
                        -(detalleBD.Cantidad * detalleBD.PrecioUnitario)
                    );

                    if (!actualizado)
                    {
                        await transaction.RollbackAsync();
                        return false;
                    }

                    // Eliminamos el detalle
                    _context.DetalleEntrada.Remove(detalleBD); 
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }









        //BORRAR ENTRADA COMPLETA CON SUS DETALLES
        public async Task<bool> DeleteEntrada(int id)
        {
            // Buscar la entrada y cargar sus detalles
            var entrada = await _context.Entrada
                .Include(e => e.DetalleEntradas)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (entrada == null)
                return false;

            // Verificar si la entrada tiene salidas relacionadas
            var salidaExistente = await _context.Salida
                .AnyAsync(s => s.DetalleSalidas
                    .Any(ds => ds.EntradaId == id));

            if (salidaExistente)
                return false;

            //  Agrupar los detalles por producto
            var detallesAgrupados = entrada.DetalleEntradas
                .GroupBy(d => d.ProductoId)
                .Select(g => new
                {
                    ProductoId = g.Key,
                    Cantidad = g.Sum(d => d.Cantidad),
                    Importe = g.Sum(d => d.Cantidad * d.PrecioUnitario)
                })
                .ToList();

            // Iniciar transacción
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                //Buscar y validar todos los inventarios
                var inventarios = new List<(InventarioStock Inventario, decimal Cantidad, decimal Importe)>();

                foreach (var detalle in detallesAgrupados)
                {
                    var inventario = await _context.Inventario
                        .FirstOrDefaultAsync(i => i.ProductoId == detalle.ProductoId);

                    if (inventario == null || inventario.Cantidad < detalle.Cantidad)
                    {
                        await transaction.RollbackAsync();
                        return false;
                    }

                    inventarios.Add((inventario, detalle.Cantidad, detalle.Importe));
                }

                //Descontar cantidad e importe
                foreach (var item in inventarios)
                {
                    item.Inventario.Cantidad -= item.Cantidad;
                    item.Inventario.Importe -= item.Importe;

                    item.Inventario.FechaActualizacion = DateTime.Now;
                    item.Inventario.UsuarioActualizacionId = 1;
                }

                //Eliminar la entrada
                _context.Entrada.Remove(entrada);

                await _context.SaveChangesAsync();

                //Confirmar transacción
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }







        public async Task<List<DropDownDto>> GetProveedor()
        {
            return await _context.Proveedor.Select(p => new DropDownDto
            {
                Text = p.Nombre,
                Value = p.Id.ToString(),

            }).ToListAsync();
        }

        public async Task<List<DropDownDto>> GetUbicacion()
        {
            return await _context.Ubicacion.Select(u => new DropDownDto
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



        private async Task<bool> AjustarInventarioEntrada(int productoId,decimal diferenciaCantidad,decimal diferenciaImporte)
        {
            var inventario = await _context.Inventario
                .FirstOrDefaultAsync(i => i.ProductoId == productoId);

            // Si no existe inventario, solamente podemos crearlo
            //// cuando estamos agregando existencias.
            if (inventario == null)
            {
                if (diferenciaCantidad <= 0)
                    return false;

                _context.Inventario.Add(new InventarioStock
                {
                    ProductoId = productoId,
                    Cantidad = diferenciaCantidad,
                    Importe = diferenciaImporte,
                    FechaActualizacion = DateTime.Now,
                    UsuarioActualizacionId = 1
                });

                return true;
            }




            // No permitir que el inventario quede negativo.
            if (inventario.Cantidad + diferenciaCantidad < 0)
                return false;

            inventario.Cantidad += diferenciaCantidad;
            inventario.Importe += diferenciaImporte;

            inventario.FechaActualizacion = DateTime.Now;
            inventario.UsuarioActualizacionId = 1;

            return true;
        }







    }
}
