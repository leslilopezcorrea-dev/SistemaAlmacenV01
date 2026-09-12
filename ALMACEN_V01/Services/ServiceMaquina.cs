using ALMACEN_V01.Models.Dto.Request.Maquina;
using ALMACEN_V01.Models.Dto.Response.Maquina;
using ALMACEN_V01.Models.Entities.Catalogos;
using ALMACEN_V01.Repository;

namespace ALMACEN_V01.Services
{
    public class ServiceMaquina
    {

        private readonly RepositoryMaquina _repositoryMaquina;
        public ServiceMaquina(RepositoryMaquina repositoryMaquina)
        {
            _repositoryMaquina = repositoryMaquina;
        }

        public async Task<List<DtoMaquina>>Get()
        {
            return await _repositoryMaquina.GetMaquina();
        }

        public async Task Save(MaquinaRequest maquinaRequest)
        {
            Maquina maquina = new Maquina()
            {
                NoEconomico= maquinaRequest.NoEconomico,
                Modelo= maquinaRequest.Modelo,
                Serie= maquinaRequest.Serie,
                Activa= maquinaRequest.Activa,
                Usuario_creacion_id=1,
                Fecha_creacion=DateTime.Now,

            };
            await _repositoryMaquina.SaveMaquina(maquina);  
        }

        public async Task<bool> Update(MaquinaRequest maquinaRequest)
        {
            return await _repositoryMaquina.UpdateMaquina(maquinaRequest);
        }
    }
}
