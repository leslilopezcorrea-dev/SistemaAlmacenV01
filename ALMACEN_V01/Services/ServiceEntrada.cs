using ALMACEN_V01.Models;
using ALMACEN_V01.Models.Dto.Request.Entrada;
using ALMACEN_V01.Models.Dto.Response;
using ALMACEN_V01.Models.Dto.Response.Entrada;
using ALMACEN_V01.Models.Entities.Movimientos;
using ALMACEN_V01.Repository;

namespace ALMACEN_V01.Services
{
    public class ServiceEntrada
    {
        private readonly RepositoryEntrada _repositoryEntrada;
        private readonly RepositoryDetalleEntrada _repositoryDetalleEntrada;

        public ServiceEntrada(RepositoryEntrada repositoryEntrada, RepositoryDetalleEntrada repositoryDetalleEntrada)
        {
            _repositoryEntrada = repositoryEntrada;
            _repositoryDetalleEntrada = repositoryDetalleEntrada;
        }

        public async Task<List<DtoEntrada>>Get(DateTime? fechaInicial,DateTime? fechaFinal,int? proveedorId)
        {
            return await _repositoryEntrada.GetEntrada(fechaInicial, fechaFinal, proveedorId);
        }


        public async Task<DtoEntradaDetalles?>GetEntradaDetalle(int id)
        {
            return await _repositoryEntrada.GetEntradaDetalle(id);
        }

        
        public async Task<OperacionResponse> SaveEntrada(EntradaRequest entradaRequest)
        {

           Entrada entrada= new Entrada()
           {
               Fecha= entradaRequest.Fecha,
               ProveedorId=entradaRequest.ProveedorId,
               NoFactura=entradaRequest.NoFactura,
               Notas=entradaRequest.Notas,
               Usuario_creacion_id = 1,
               Fecha_creacion = DateTime.Now,

           };
            foreach (var e in entradaRequest.DetalleEntradas) 
            {
               
                    entrada.DetalleEntradas.Add(new DetalleEntrada
                    {
                        EntradaId = entrada.Id,
                        ProductoId = e.ProductoId,
                        Cantidad = e.Cantidad,
                        PrecioUnitario = e.PrecioUnitario,
                        UbicacionId = e.UbicacionId,
                        Usuario_creacion_id = 1,
                        Fecha_creacion = DateTime.Now,



                    });

                
                
            }

          return  await _repositoryEntrada.SaveEntrada(entrada);
        }


        public async Task<OperacionResponse> Update(EntradaRequest entradaRequest)
        {
            return await _repositoryEntrada.UpdateEntrada(entradaRequest);
           
          
        }

        public async Task<bool> DeleteDetalle(EntradaRequest entradaRequest)
        {
            return await _repositoryEntrada.DeleteDetalle(entradaRequest);


        }

        public async Task<bool> DeleteE(int id)
        {
           
           return await _repositoryEntrada.DeleteEntrada(id);

        }




        //DROPS

        public async Task<List<DropDownDto>> DropProveedor()
        {
            return await _repositoryEntrada.GetProveedor();
        }


            public async Task<List<DropDownDto>> DropUbicacion()
        {
            return await _repositoryEntrada.GetUbicacion();
        }

        public async Task<List<DropDownDto>>DropProducto()
        {
            return await _repositoryEntrada.GetProducto();  
        }
    }
}
