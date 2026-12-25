using ALMACEN_V01.Models.Dto.Request.Receptor;
using ALMACEN_V01.Models.Dto.Response.Receptor;
using ALMACEN_V01.Models.Entities.Catalogos;
using ALMACEN_V01.Repository;

namespace ALMACEN_V01.Services
{
    public class ServiceReceptor
    {
        private readonly RepositoryReceptor _repositoryReceptor;

        public ServiceReceptor (RepositoryReceptor repositoryReceptor)
        {
            _repositoryReceptor = repositoryReceptor;
        }

        //llamamos al metodo que esta en el repositorio
       public async Task<List<DtoReceptor>> Get()
        {
            return await _repositoryReceptor.GetReceptor();
        }

        //Creamos el objeto
        public async Task Save(ReceptorRequest receptorRequest)
        {
            Receptor receptor = new Receptor()
            {
                Nombre = receptorRequest.Nombre,
                Area = receptorRequest.Area,
                Activo = receptorRequest.Activo,
                Usuario_creacion_id = 1,
                Fecha_creacion = DateTime.Now
            };
            await _repositoryReceptor.SaveReceptor(receptor);
        }

        //llamamos al metodo

        public async Task<bool> Update(ReceptorRequest receptorRequest)
        {
           return await _repositoryReceptor.UpdateReceptor(receptorRequest);
        }
    }
}
