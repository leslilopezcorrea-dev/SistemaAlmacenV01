using ALMACEN_V01.Models.Dto.Response;
using ALMACEN_V01.Models.Dto.Response.Salida;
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


        public async Task<List<DtoSalida>> Get()
        {
            return await _repositorySalida.GetSalida();
        }

        public async Task<DtoSalidasDetalles?>GetSalidaDetalle(int id)
        {
            return await _repositorySalida.GetSalidaDetalle(id);
        }


        public async Task<List<DtoEntradaSeleccionada>> GetEntradaSelect(int id)
        {
            return await _repositorySalida.DropEntradaSelect(id);
        }




        public async Task<List<DropDownDto>>DropReceptor()
        {
            return await _repositorySalida.GetDropReceptor();
        }

        public async Task<List<DropDownDto>> DropCentro()
        {
            return await _repositorySalida.GetDropCentro();
        }

        public async Task<List<DropDownDto>> DropUbicacion()
        {
            return await _repositorySalida.GetDropUbicacion();
        }

        public async Task<List<DropDownDto>> DropMaquina()
        {
            return await _repositorySalida.GetDropMaquina();
        }
    }
}
