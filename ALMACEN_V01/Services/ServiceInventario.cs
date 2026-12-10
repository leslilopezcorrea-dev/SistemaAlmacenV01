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




        public async Task<List<DtoInventario>>Get()
        {
            return await _repositoryInventario.GetInventario();
        }
    }
}
