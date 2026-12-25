using ALMACEN_V01.Data;
using ALMACEN_V01.Models;
using ALMACEN_V01.Models.Dto.Request.Salida;
using ALMACEN_V01.Models.Dto.Response;
using ALMACEN_V01.Models.Dto.Response.Salida;
using ALMACEN_V01.Models.Entities.Inventario;
using ALMACEN_V01.Models.Entities.Movimientos;

using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace ALMACEN_V01.Repository
{
    public class RepositorySalida
    {

        private readonly AlmacenSistemaContext _context;
        private readonly RepositoryInventario _repositoryInventario;

        public RepositorySalida(AlmacenSistemaContext context, RepositoryInventario repositoryInventario)
        {
            _context = context;
            _repositoryInventario = repositoryInventario;
        }

        //METODO GET 
        // Obtenemos las salidas con filtros
        public async Task<List<DtoSalida>> GetSalida(DateTime? fechaInicial,DateTime? fechaFinal,int? receptorId)
        {
            var query = _context.Salida.AsQueryable();

            // Si no se proporciona un rango, mostrar el mes actual
            if (!fechaInicial.HasValue && !fechaFinal.HasValue)
            {
                var hoy = DateTime.Today;
                var primerDiaMes = new DateTime(hoy.Year, hoy.Month, 1);
                var primerDiaMesSiguiente = primerDiaMes.AddMonths(1);

                query = query.Where(s =>
                    s.Fecha >= primerDiaMes &&
                    s.Fecha < primerDiaMesSiguiente);
            }
            else if (fechaInicial.HasValue && fechaFinal.HasValue)
            {
                // Aplicar rango de fechas completo
                var fechaLimite = fechaFinal.Value.Date.AddDays(1);

                query = query.Where(s =>
                    s.Fecha >= fechaInicial.Value.Date &&
                    s.Fecha < fechaLimite);
            }

            // Filtrar por receptor
            if (receptorId.HasValue)
            {
                query = query.Where(s => s.ReceptorId == receptorId.Value);
            }

            return await query
                .OrderByDescending(s => s.Fecha)
                .Select(s => new DtoSalida
                {
                    Id = s.Id,
                    Fecha = s.Fecha,
                    ReceptorId = s.ReceptorId,
                    Receptor = s.Receptor.Nombre,
                    Descripcion = s.Descripcion
                })
                .ToListAsync();
        }

        //Metodo para llevar la entrada y sus detalles al darle click al boton editar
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
                   DetalleEntradaId=d.DetalleEntradaId,
                  
                  // SalidaId= s.Id,
                   EntradaId= d.EntradaId,
                   Factura=d.Entrada.NoFactura,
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




        //METODO BUSCAR PRODUCTO
        //LLevamos cada detalle de la entrada de el producto seleccionado
        public async Task<List<DtoEntradaSeleccionada>> DropEntradaSelect(int productoId)
        {
            return await _context.DetalleEntrada.Where(d=> d.ProductoId== productoId).Select(e=>
            new DtoEntradaSeleccionada
            {
                 DetalleEntradaId=e.Id,
                Id= e.EntradaId,
                Fecha=e.Entrada.Fecha,
                Producto=e.Producto.Nombre,
                ProductoId=e.ProductoId,
                Ubicacion=$"{e.Ubicacion.Nivel}-{e.Ubicacion.Estante}",
                UbicacionId=e.UbicacionId,
                Proveedor=e.Entrada.Proveedor.Nombre, 
                ProveedorId=e.Entrada.ProveedorId,
                PrecioUnitario= e.PrecioUnitario,

                //Restamos la suma de salidas de un detalle en especifico a la cantidad de detalles entradas
                //Asi obtenemos cuanto vamos quitando de cada detalle entrada
                Disponible= e.Cantidad
                -
                _context.DetalleSalida.Where(s=> s.DetalleEntradaId== e.Id)
                .Sum(s=>s.Cantidad)
                

            }).ToListAsync();
        }


        //Metodo guardar salida
        public async Task<OperacionResponse> SaveSalida(Salida salida)
        {
            //iniciamos transaccion
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                foreach (var detalle in salida.DetalleSalidas)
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
                            Mensaje = $"No existe inventario para el producto {detalle.ProductoId}."
                        };
                    }

                    if (inventario.Cantidad < detalle.Cantidad)
                    {
                        await transaction.RollbackAsync();

                        return new OperacionResponse
                        {
                            Exito = false,
                            Mensaje = $"No hay suficiente inventario para el producto {detalle.ProductoId}. Disponible: {inventario.Cantidad}, solicitado: {detalle.Cantidad}."
                        };
                    }

                    _repositoryInventario.RestarStock(detalle, inventario);
                }

                _context.Add(salida);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new OperacionResponse
                {
                    Exito = true,
                    Mensaje = "La salida se registró correctamente."
                };
            }
            catch (Exception ex)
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

        public async Task<OperacionResponse> UpdateSalida(SalidaRequest salidaRequest)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // Buscar salidas y sus detalles
                var IdActualizar = await _context.Salida
                    .Include(s => s.DetalleSalidas)
                    .FirstOrDefaultAsync(s => s.Id == salidaRequest.Id);

                if (IdActualizar == null)
                {
                    await transaction.RollbackAsync();

                    return new OperacionResponse
                    {
                        Exito = false,
                        Mensaje = "No se encontró la salida."
                    };
                }

                // Detectar cambios en la cabecera
                bool cambiosSalida =
                    IdActualizar.Fecha != salidaRequest.Fecha ||
                    IdActualizar.ReceptorId != salidaRequest.ReceptorId ||
                    IdActualizar.Descripcion != salidaRequest.Descripcion;

                if (cambiosSalida)
                {
                    IdActualizar.Fecha = salidaRequest.Fecha;
                    IdActualizar.ReceptorId = salidaRequest.ReceptorId;
                    IdActualizar.Descripcion = salidaRequest.Descripcion;

                    IdActualizar.Usuario_modificacion_id = 1;
                    IdActualizar.Fecha_modificacion = DateTime.Now;
                }

                // Recorrer detalles recibidos
                foreach (var detalle in salidaRequest.DetalleSalida)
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
                                Mensaje = "La cantidad debe ser mayor que cero."
                            };
                        }

                        // Buscar detalle de entrada
                        var detalleEntrada = await _context.DetalleEntrada
                            .FirstOrDefaultAsync(d =>
                                d.Id == detalle.DetalleEntradaId);

                        if (detalleEntrada == null)
                        {
                            await transaction.RollbackAsync();

                            return new OperacionResponse
                            {
                                Exito = false,
                                Mensaje = "No se encontró el detalle de entrada seleccionado."
                            };
                        }

                        // Consultar salidas existentes de esa entrada
                        decimal otrasSalidas = await _context.Salida
                            .SelectMany(s => s.DetalleSalidas)
                            .Where(ds =>
                                ds.DetalleEntradaId == detalle.DetalleEntradaId)
                            .SumAsync(ds => (decimal?)ds.Cantidad) ?? 0;

                        // Contabilizar los detalles nuevos agregados
                        // durante este mismo recorrido
                        decimal salidasPendientes = IdActualizar.DetalleSalidas
                            .Where(d =>
                                d.Id == 0 &&
                                d.DetalleEntradaId == detalle.DetalleEntradaId)
                            .Sum(d => d.Cantidad);

                        decimal disponible = detalleEntrada.Cantidad
                                             - otrasSalidas
                                             - salidasPendientes;

                        if (detalle.Cantidad > disponible)
                        {
                            await transaction.RollbackAsync();

                            return new OperacionResponse
                            {
                                Exito = false,
                                Mensaje = $"Solamente hay {disponible} unidades disponibles del detalle de entrada seleccionado."
                            };
                        }

                        // Buscar inventario general
                        var inventario = await _context.Inventario
                            .FirstOrDefaultAsync(i =>
                                i.ProductoId == detalle.ProductoId);

                        if (inventario == null ||
                            inventario.Cantidad < detalle.Cantidad)
                        {
                            await transaction.RollbackAsync();

                            return new OperacionResponse
                            {
                                Exito = false,
                                Mensaje = "No hay suficiente inventario general para completar la salida."
                            };
                        }

                        // Descontar inventario
                        inventario.Cantidad -= detalle.Cantidad;

                        inventario.Importe -=
                            detalle.Cantidad * detalle.PrecioUnitario;

                        inventario.FechaActualizacion = DateTime.Now;
                        inventario.UsuarioActualizacionId = 1;

                        // Agregar detalle nuevo
                        IdActualizar.DetalleSalidas.Add(new DetalleSalida
                        {
                            DetalleEntradaId = detalle.DetalleEntradaId,
                            ProductoId = detalle.ProductoId,
                            EntradaId = detalle.EntradaId,
                            Cantidad = detalle.Cantidad,
                            PrecioUnitario = detalle.PrecioUnitario,
                            UbicacionId = detalle.UbicacionId,
                            MaquinaId = detalle.MaquinaId,
                            CentroId = detalle.CentroId,

                            Usuario_creacion_id = 1,
                            Fecha_creacion = DateTime.Now
                        });

                        continue;
                    }

                 
                    //  EDITAR UN DETALLE EXISTENTE
                

                    var detalleBD = IdActualizar.DetalleSalidas
                        .FirstOrDefault(d => d.Id == detalle.Id);

                    if (detalleBD == null)
                    {
                        await transaction.RollbackAsync();

                        return new OperacionResponse
                        {
                            Exito = false,
                            Mensaje = "No se encontró el detalle de salida."
                        };
                    }

                    // No permitir cambiar producto ni origen
                    if (detalleBD.ProductoId != detalle.ProductoId ||
                        detalleBD.EntradaId != detalle.EntradaId ||
                        detalleBD.DetalleEntradaId != detalle.DetalleEntradaId)
                    {
                        await transaction.RollbackAsync();

                        return new OperacionResponse
                        {
                            Exito = false,
                            Mensaje = "No puedes cambiar el producto o la entrada de origen de una salida existente."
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

             
                    // SI AUMENTA LA CANTIDAD
              

                    if (detalle.Cantidad > detalleBD.Cantidad)
                    {
                        // Buscar detalle de entrada original
                        var detalleEntrada = await _context.DetalleEntrada
                            .FirstOrDefaultAsync(d =>
                                d.Id == detalleBD.DetalleEntradaId);

                        if (detalleEntrada == null)
                        {
                            await transaction.RollbackAsync();

                            return new OperacionResponse
                            {
                                Exito = false,
                                Mensaje = "No se encontró el detalle de entrada de origen."
                            };
                        }

                        // Sumar las demás salidas
                        decimal otrasSalidas = await _context.Salida
                            .SelectMany(s => s.DetalleSalidas)
                            .Where(ds =>
                                ds.DetalleEntradaId == detalleBD.DetalleEntradaId &&
                                ds.Id != detalleBD.Id)
                            .SumAsync(ds => (decimal?)ds.Cantidad) ?? 0;

                        decimal disponible =
                            detalleEntrada.Cantidad - otrasSalidas;

                        if (detalle.Cantidad > disponible)
                        {
                            await transaction.RollbackAsync();

                            return new OperacionResponse
                            {
                                Exito = false,
                                Mensaje = $"No hay suficiente cantidad. Del detalle de entrada seleccionado solamente hay {disponible} unidades disponibles."
                            };
                        }

                        // Calcular diferencia
                        decimal diferencia =
                            detalle.Cantidad - detalleBD.Cantidad;

                        // Buscar inventario
                        var inventario = await _context.Inventario
                            .FirstOrDefaultAsync(i =>
                                i.ProductoId == detalleBD.ProductoId);

                        if (inventario == null ||
                            inventario.Cantidad < diferencia)
                        {
                            await transaction.RollbackAsync();

                            return new OperacionResponse
                            {
                                Exito = false,
                                Mensaje = "No hay suficiente inventario general para completar la salida."
                            };
                        }

                        // Descontar solamente la diferencia
                        inventario.Cantidad -= diferencia;

                        inventario.Importe -=
                            diferencia * detalleBD.PrecioUnitario;

                        inventario.FechaActualizacion = DateTime.Now;
                        inventario.UsuarioActualizacionId = 1;
                    }

                  
                    // SI DISMINUYE LA CANTIDAD
                 

                    if (detalle.Cantidad < detalleBD.Cantidad)
                    {
                        decimal diferencia =
                            detalleBD.Cantidad - detalle.Cantidad;

                        var inventario = await _context.Inventario
                            .FirstOrDefaultAsync(i =>
                                i.ProductoId == detalleBD.ProductoId);

                        if (inventario == null)
                        {
                            await transaction.RollbackAsync();

                            return new OperacionResponse
                            {
                                Exito = false,
                                Mensaje = "No se encontró el inventario del producto."
                            };
                        }

                        // Devolver la diferencia
                        inventario.Cantidad += diferencia;

                        inventario.Importe +=
                            diferencia * detalleBD.PrecioUnitario;

                        inventario.FechaActualizacion = DateTime.Now;
                        inventario.UsuarioActualizacionId = 1;
                    }

                   
                    // ACTUALIZAR DATOS DEL DETALLE
                    

                    detalleBD.Cantidad = detalle.Cantidad;
                    detalleBD.UbicacionId = detalle.UbicacionId;
                    detalleBD.MaquinaId = detalle.MaquinaId;
                    detalleBD.CentroId = detalle.CentroId;

                    detalleBD.Usuario_modificacion_id = 1;
                    detalleBD.Fecha_modificacion = DateTime.Now;
                }

                // guardar cambios
                await _context.SaveChangesAsync();

                // Confirmar transaccion
                await transaction.CommitAsync();

                return new OperacionResponse
                {
                    Exito = true,
                    Mensaje = "La salida se actualizó correctamente."
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                return new OperacionResponse
                {
                    Exito = false,
                    Mensaje = ex.Message
                };
            }
        }

        //METODO DELETE DETALLES

        //Eliminar detalles de una salida

        public async Task<OperacionResponse> DeleteDetalle(SalidaRequest salidaRequest)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // BUuscar salidas y sus detalles
                var salida = await _context.Salida
                    .Include(s => s.DetalleSalidas)
                    .FirstOrDefaultAsync(s => s.Id == salidaRequest.Id);

                if (salida == null)
                {
                    await transaction.RollbackAsync();

                    return new OperacionResponse
                    {
                        Exito = false,
                        Mensaje = "No se encontró la salida relacionada con los detalles."
                    };
                }

                if (salidaRequest.IdEliminados == null ||
                    !salidaRequest.IdEliminados.Any())
                {
                    await transaction.RollbackAsync();

                    return new OperacionResponse
                    {
                        Exito = false,
                        Mensaje = "No se recibieron detalles para eliminar."
                    };
                }

                // Recorrer detalles eliminados
                foreach (var idDetalle in salidaRequest.IdEliminados.Distinct())
                {
                    var detalleBD = salida.DetalleSalidas
                        .FirstOrDefault(d => d.Id == idDetalle);

                    if (detalleBD == null)
                    {
                        await transaction.RollbackAsync();

                        return new OperacionResponse
                        {
                            Exito = false,
                            Mensaje = "No se encontró uno de los detalles que deseas eliminar."
                        };
                    }

                    // Buscar inventario
                    var inventario = await _context.Inventario
                        .FirstOrDefaultAsync(i =>
                            i.ProductoId == detalleBD.ProductoId);

                    if (inventario == null)
                    {
                        await transaction.RollbackAsync();

                        return new OperacionResponse
                        {
                            Exito = false,
                            Mensaje = "No se encontró el inventario del producto relacionado."
                        };
                    }

                    // devolver cantidad e importe
                    inventario.Cantidad += detalleBD.Cantidad;

                    inventario.Importe +=
                        detalleBD.Cantidad * detalleBD.PrecioUnitario;

                    inventario.FechaActualizacion = DateTime.Now;
                    inventario.UsuarioActualizacionId = 1;

                    // Eliminar detalles
                    _context.DetalleSalida.Remove(detalleBD);
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new OperacionResponse
                {
                    Exito = true,
                    Mensaje = "Los detalles de salida se eliminaron correctamente."
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                return new OperacionResponse
                {
                    Exito = false,
                    Mensaje = "Ocurrió un error al eliminar los detalles de salida: " + ex.Message
                };
            }
        }


        //METODO DELETE ENTRADA Y SUS DETALLES

        // ELIMINAR SALIDA COMPLETA Y SUS DETALLES

        public async Task<OperacionResponse> DeleteSalida(int id)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // Buscar salida y sus detalles
                var salida = await _context.Salida
                    .Include(s => s.DetalleSalidas)
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (salida == null)
                {
                    await transaction.RollbackAsync();

                    return new OperacionResponse
                    {
                        Exito = false,
                        Mensaje = "No se encontró la salida que deseas eliminar."
                    };
                }

                // Recorrer detalles
                foreach (var detalle in salida.DetalleSalidas)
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

                    //Devolver cantidad e importe
                    inventario.Cantidad += detalle.Cantidad;

                    inventario.Importe +=
                        detalle.Cantidad * detalle.PrecioUnitario;

                    inventario.FechaActualizacion = DateTime.Now;
                    inventario.UsuarioActualizacionId = 1;
                }

                // Eliminar salidas y sus detalles
                _context.Salida.Remove(salida);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new OperacionResponse
                {
                    Exito = true,
                    Mensaje = "La salida se eliminó correctamente."
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                return new OperacionResponse
                {
                    Exito = false,
                    Mensaje = "Ocurrió un error al eliminar la salida: " + ex.Message
                };
            }
        }



        //Drops

        public async Task<List<DropDownDto>>GetDropReceptor()
        {
            return await _context.Receptor.Where(a=>a.Activo!=false).Select(p => new DropDownDto
            {
               
                Text=p.Nombre,
                Value = p.Id.ToString(),

            }).ToListAsync();
        }

        public async Task<List<DropDownDto>> GetDropMaquina()
        {
            return await _context.Maquina.Where(a=>a.Activa!=false).Select(m => new DropDownDto
            {

                Text =$"{m.Modelo}-{m.NoEconomico}" ,
                Value = m.Id.ToString(),

            }).ToListAsync();
        }

        public async Task<List<DropDownDto>> GetDropCentro()
        {
            return await _context.CentroDeCosto.Where(a=>a.Activo!=false).Select(c => new DropDownDto
            {

                Text =c.Nombre,
                Value = c.Id.ToString(),

            }).ToListAsync();
        }

   


        public async Task<List<DropDownDto>> GetDropProducto()
        {
            return await _context.Producto.Where(a=>a.Activo!=false).Select(p => new DropDownDto
            {

                Text = p.Nombre,
                Value = p.Id.ToString(),

            }).ToListAsync();
        }
    }
}
