using ALMACEN_V01.Models;
using ALMACEN_V01.Models.Dto.Request.Salida;
using ALMACEN_V01.Models.Dto.Response;
using ALMACEN_V01.Models.Dto.Response.Salida;
using ALMACEN_V01.Models.Entities.Movimientos;
using ALMACEN_V01.Repository;

namespace ALMACEN_V01.Services
{
    public class ServiceSalida
    {

        private readonly RepositorySalida _repositorySalida;

        public ServiceSalida(RepositorySalida repositorySalida)
        {
            _repositorySalida = repositorySalida;
        }


        public async Task<List<DtoSalida>> GetSalida(DateTime? fechaInicial, DateTime? fechaFinal, int? receptorId)
        {
            return await _repositorySalida.GetSalida(fechaInicial,fechaFinal,receptorId);
        }

        public async Task<DtoSalidasDetalles?>GetSalidaDetalle(int id)
        {
            return await _repositorySalida.GetSalidaDetalle(id);
        }


        public async Task<List<DtoEntradaSeleccionada>> GetEntradaSelect(int id)
        {
            return await _repositorySalida.DropEntradaSelect(id);
        }

        //CREAMOS EL OBJETO PARA GUADARLO
        public async Task<OperacionResponse> SaveSalida(SalidaRequest salidaRequest)
        {
            Salida salida= new Salida()
            {
                Fecha= salidaRequest.Fecha,
                ReceptorId= salidaRequest.ReceptorId,
                Descripcion= salidaRequest.Descripcion,
                Usuario_creacion_id= 1,
                Fecha_creacion= DateTime.Now,

            };

            foreach( var s in salidaRequest.DetalleSalida)
            {
                salida.DetalleSalidas.Add(new DetalleSalida
                {
                    DetalleEntradaId=s.DetalleEntradaId,
                    EntradaId = s.EntradaId,
                    ProductoId = s.ProductoId,
                    PrecioUnitario = s.PrecioUnitario,
                    Cantidad = s.Cantidad,
                    MaquinaId = s.MaquinaId,
                    CentroId = s.CentroId,
                    UbicacionId = s.UbicacionId,
                    Usuario_creacion_id=1,
                    Fecha_creacion= DateTime.Now,
                });
            }

            return await _repositorySalida.SaveSalida(salida);
        }


        public async Task<OperacionResponse> Update(SalidaRequest salidaRequest)
        {
            return await _repositorySalida.UpdateSalida(salidaRequest);
        }



        public async Task<bool> DeleteDetalle(SalidaRequest salidaRequest)
        {
            return await _repositorySalida.DeleteDetalle(salidaRequest);
        }

        public async Task<bool> DeleteSalida(int id)
        {
            return await _repositorySalida.DeleteSalida(id);
        }



        //DROPS

        public async Task<List<DropDownDto>>DropReceptor()
        {
            return await _repositorySalida.GetDropReceptor();
        }

        public async Task<List<DropDownDto>> DropCentro()
        {
            return await _repositorySalida.GetDropCentro();
        }

        /*public async Task<List<DropDownDto>> DropUbicacion()
        {
            return await _repositorySalida.GetDropUbicacion();
        }
        */
        public async Task<List<DropDownDto>> DropMaquina()
        {
            return await _repositorySalida.GetDropMaquina();
        }
    }
}
