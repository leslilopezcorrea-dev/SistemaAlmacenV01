using ALMACEN_V01.Models.Dto.Request.TipoInventario;
using ALMACEN_V01.Models.Dto.Response.TipoInventario;
using ALMACEN_V01.Models.Entities;
using ALMACEN_V01.Repository;

namespace ALMACEN_V01.Services
{
    public class ServiceTipoInventario
    {

        private readonly RepositoryTipoInventario _repositoryTipoInventario;

        public ServiceTipoInventario(RepositoryTipoInventario repositoryTipoInventario)
        {
            _repositoryTipoInventario = repositoryTipoInventario;
        }

        //llamamos a los metodos que estan en el repositorio
        public async Task<List<DtoTipoInventario>>Get()
        {
            return await _repositoryTipoInventario.GetTipoInventario();
        }


        public async Task<bool> Save(TipoInventarioRequest tipoInventarioRequest)
        {    

         return  await _repositoryTipoInventario.SaveTipoInventario(tipoInventarioRequest);
        }

        public async Task<bool> Update(TipoInventarioRequest tipoInventarioRequest)
        {

            return await _repositoryTipoInventario.UpdateTipoInventario(tipoInventarioRequest);
        }



    }
}
