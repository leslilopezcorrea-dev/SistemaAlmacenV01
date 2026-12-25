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


        //Obtenemos las entradas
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
               
                // Buscar entrada y sus detalles
      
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

               
                // Recorrer detalles recibidos

                foreach (var detalle in entradaRequest.DetalleEntradas)
                {
                    
                    // Agregar un detalle nuevo
                  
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

                    
                    //  buscar detalle existente
                  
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

                  
                    //  Detectar cambios en el detalle
                    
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

                    
                    // Calcular existencias disponibles

                    decimal cantidadDisponibleAnterior =
                        detalleBD.Cantidad - cantidadDespachada;

                    decimal cantidadDisponibleNueva =
                        detalle.Cantidad - cantidadDespachada;

                    
                    //Calcular diferencias de inventario
                   

                    decimal diferenciaCantidad =
                        detalle.Cantidad - detalleBD.Cantidad;

                    decimal importeAnterior =
                        cantidadDisponibleAnterior * detalleBD.PrecioUnitario;

                    decimal importeNuevo =
                        cantidadDisponibleNueva * detalle.PrecioUnitario;

                    decimal diferenciaImporte =
                        importeNuevo - importeAnterior;

                   
                    // Actualizar inventario
                   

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

                    
                    //Actualizar datos del detalle
                  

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




        public async Task<OperacionResponse> DeleteDetalle(EntradaRequest entradaRequest)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
           
                //Buscar entradas y sus detalles
               
                var entrada = await _context.Entrada
                    .Include(e => e.DetalleEntradas)
                    .FirstOrDefaultAsync(e => e.Id == entradaRequest.Id);

                if (entrada == null)
                {
                    await transaction.RollbackAsync();

                    return new OperacionResponse
                    {
                        Exito = false,
                        Mensaje = "No se encontró la entrada relacionada con los detalles."
                    };
                }

              
                // Recorrer los detalles eliminados
              
                foreach (var idEliminado in entradaRequest.IdEliminados)
                {
                    var detalleBD = entrada.DetalleEntradas
                        .FirstOrDefault(d => d.Id == idEliminado);

                    if (detalleBD == null)
                        continue;

               
                    // Verificar si tiene salidas
        
                    bool tieneSalidas = await _context.DetalleSalida
                        .AnyAsync(ds => ds.DetalleEntradaId == detalleBD.Id);

                    if (tieneSalidas)
                    {
                        await transaction.RollbackAsync();

                        return new OperacionResponse
                        {
                            Exito = false,
                            Mensaje = "No puedes eliminar este detalle porque ya tiene salidas relacionadas."
                        };
                    }

                
                    // Restar del inventario
                  

                    bool actualizado = await AjustarInventarioEntrada(
                        detalleBD.ProductoId,
                        -detalleBD.Cantidad,
                        -(detalleBD.Cantidad * detalleBD.PrecioUnitario)
                    );

                    if (!actualizado)
                    {
                        await transaction.RollbackAsync();

                        return new OperacionResponse
                        {
                            Exito = false,
                            Mensaje = "No se pudo ajustar el inventario al eliminar el detalle."
                        };
                    }

                 
                    // Eliminar detalles
                  

                    _context.DetalleEntrada.Remove(detalleBD);
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new OperacionResponse
                {
                    Exito = true,
                    Mensaje = "Los detalles de entrada se eliminaron correctamente."
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                return new OperacionResponse
                {
                    Exito = false,
                    Mensaje = "Ocurrió un error al eliminar los detalles de entrada: " + ex.Message
                };
            }
        }








        //BORRAR ENTRADA COMPLETA CON SUS DETALLES

        public async Task<OperacionResponse> DeleteEntrada(int id)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
               
                //Buscar Entrada y sus detalles
              

                var entrada = await _context.Entrada
                    .Include(e => e.DetalleEntradas)
                    .FirstOrDefaultAsync(e => e.Id == id);

                if (entrada == null)
                {
                    await transaction.RollbackAsync();

                    return new OperacionResponse
                    {
                        Exito = false,
                        Mensaje = "No se encontró la entrada que deseas eliminar."
                    };
                }

               
                // Verificar si tiene salidas
               

                var salidaExistente = await _context.DetalleSalida
                    .AnyAsync(ds => ds.EntradaId == id);

                if (salidaExistente)
                {
                    await transaction.RollbackAsync();

                    return new OperacionResponse
                    {
                        Exito = false,
                        Mensaje = "No puedes eliminar esta entrada porque tiene salidas relacionadas."
                    };
                }

                
                //  Agrupar detalles por producto
              
                var detallesAgrupados = entrada.DetalleEntradas
                    .GroupBy(d => d.ProductoId)
                    .Select(g => new
                    {
                        ProductoId = g.Key,
                        Cantidad = g.Sum(d => d.Cantidad),
                        Importe = g.Sum(d => d.Cantidad * d.PrecioUnitario)
                    })
                    .ToList();

                
                //  Buscar y validar inventario
               

                var inventarios = new List<(
                    InventarioStock Inventario,
                    decimal Cantidad,
                    decimal Importe)>();

                foreach (var detalle in detallesAgrupados)
                {
                    var inventario = await _context.Inventario
                        .FirstOrDefaultAsync(i =>
                            i.ProductoId == detalle.ProductoId);

                    if (inventario == null)
                    {
                        await transaction.RollbackAsync();

                        return new OperacionResponse
                        {
                            Exito = false,
                            Mensaje = $"No se encontró el inventario del producto con ID {detalle.ProductoId}."
                        };
                    }

                    if (inventario.Cantidad < detalle.Cantidad)
                    {
                        await transaction.RollbackAsync();

                        return new OperacionResponse
                        {
                            Exito = false,
                            Mensaje = $"No hay suficiente inventario para eliminar la entrada del producto con ID {detalle.ProductoId}."
                        };
                    }

                    inventarios.Add((
                        inventario,
                        detalle.Cantidad,
                        detalle.Importe
                    ));
                }

                
                // Descontar cantidad e importe
                

                foreach (var item in inventarios)
                {
                    item.Inventario.Cantidad -= item.Cantidad;
                    item.Inventario.Importe -= item.Importe;

                    item.Inventario.FechaActualizacion = DateTime.Now;
                    item.Inventario.UsuarioActualizacionId = 1;
                }

                
                // Eliminar entrada
               

                _context.Entrada.Remove(entrada);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new OperacionResponse
                {
                    Exito = true,
                    Mensaje = "La entrada se eliminó correctamente."
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                return new OperacionResponse
                {
                    Exito = false,
                    Mensaje = "Ocurrió un error al eliminar la entrada: " + ex.Message
                };
            }
        }


        //DROPS
        public async Task<List<DropDownDto>> GetProveedor()
        {
            return await _context.Proveedor.Where(a=>a.Activo!=false).Select(p => new DropDownDto
            {
                Text = p.Nombre,
                Value = p.Id.ToString(),

            }).ToListAsync();
        }

        public async Task<List<DropDownDto>> GetUbicacion()
        {
            return await _context.Ubicacion.Where(a => a.Activa!= false).Select(u => new DropDownDto
            {
                Text = $"{u.Nivel}-{u.Estante}",
                Value = u.Id.ToString(),

            }).ToListAsync();
        }


        public async Task<List<DropDownDto>> GetProducto()
        {
            return await _context.Producto.Where(a => a.Activo != false).Select(p => new DropDownDto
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
