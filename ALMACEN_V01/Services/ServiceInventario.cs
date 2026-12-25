using ALMACEN_V01.Models.Dto.Response;
using ALMACEN_V01.Models.Dto.Response.Inventario;
using ALMACEN_V01.Repository;

namespace ALMACEN_V01.Services
{
    public class ServiceInventario
    {

        private readonly RepositoryInventario _repositoryInventario;
        public ServiceInventario(RepositoryInventario repositoryInventario)
        {
            _repositoryInventario = repositoryInventario;
        }



        //llamamos a los metodos que estan en el repositorio
        public async Task<List<DtoInventario>>Get()
        {
            return await _repositoryInventario.GetInventario();
        }

        public async Task<List<DtoExistenciaUbicacion>> GetDetallesProducto(int ProductoId, int? UbicacionId)
        {
            return await _repositoryInventario.GetInventarioDetalles(ProductoId, UbicacionId);
        }

        public async Task<DtoKardexResultado> GetKardexProducto(int productoId, int? mes, int? anio,int? ubicacionId)
        {
            return await _repositoryInventario.GetKardex(productoId,mes, anio, ubicacionId);
        }


        public async Task<int> GetAnioInicialKardex(int ProductoId)
        {
            return await _repositoryInventario.GetAnioInicialKardex(ProductoId);
        }

        public async Task<List<DtoDetalleEntradas>> GetDetallesEntradas(int ProductoId, int UbicacionId)
        {
            return await _repositoryInventario.GetDetalleEntradas( ProductoId, UbicacionId);
        }



        public async Task<DtoInventarioKpis> GetKpis()
        {
            return await _repositoryInventario.GetInventarioKpis();
        }



        public async Task<List<DropDownDto>> DropUbicacion()
        {
            return await  _repositoryInventario.GetUbicacion();
        }
    }
}
