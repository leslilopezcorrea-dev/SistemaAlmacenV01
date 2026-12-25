using ALMACEN_V01.Models.Dto.Request.Ubicacion;
using ALMACEN_V01.Models.Dto.Response.Ubicacion;
using ALMACEN_V01.Models.Entities.Catalogos;
using ALMACEN_V01.Repository;

namespace ALMACEN_V01.Services
{
    public class ServiceUbicacion
    { 
        private readonly RepositoryUbicacion _repositoryUbicacion;
        public ServiceUbicacion(RepositoryUbicacion repositoryUbicacion)
        {
            _repositoryUbicacion = repositoryUbicacion;
        }


        //llamamos al metodo que esta en el repositorio
        public async Task<List<DtoUbicacion>> Get()
        {
            return await _repositoryUbicacion.GetUbicacion();
        }

        //Creamos el objeto
        public async Task Save(UbicacionRequest ubicaciondtoRequest)
        {
            Ubicacion ubicacion = new Ubicacion()
            {
                Estante = ubicaciondtoRequest.Estante,
                Nivel = ubicaciondtoRequest.Nivel,
                Descripcion = ubicaciondtoRequest.Descripcion,
                Activa = ubicaciondtoRequest.Activa,
                Usuario_creacion_id = 1,
                Fecha_creacion=DateTime.Now,
            };
             await _repositoryUbicacion.SaveUbicacion(ubicacion);   
        }

        //llamamos al metodo
        public async Task<bool> Update(UbicacionRequest ubicaciondtoRequest)
        {
         return  await _repositoryUbicacion.UpdateUbicacion(ubicaciondtoRequest);
        }
    }
}
