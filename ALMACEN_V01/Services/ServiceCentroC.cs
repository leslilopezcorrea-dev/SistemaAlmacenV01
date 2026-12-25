using ALMACEN_V01.Models.Dto.Request.CentroC;
using ALMACEN_V01.Models.Dto.Response.CentroC;
using ALMACEN_V01.Models.Entities.Catalogos;
using ALMACEN_V01.Repository;

namespace ALMACEN_V01.Services
{
    public class ServiceCentroC
    {

        private readonly RepositoryCentroC _repositoryCentroC;
        public ServiceCentroC (RepositoryCentroC repositoryCentroC)
        {
            _repositoryCentroC = repositoryCentroC;
        }



        //llamamos al metodo GetCentro del repositorio
        public async Task<List<DtoCentroC>>Get()
        {
         return await   _repositoryCentroC.GetCentroC();
        }


        //Creamos el objeto
        public async Task Save(CentroCRequest centroCRequest)
        {
            CentroDeCosto centroCosto= new CentroDeCosto()
            {
                Nombre= centroCRequest.Nombre,
                Descripcion=centroCRequest.Descripcion,
                Activo=centroCRequest.Activo,
                Usuario_creacion_id=1,
                //Este usuario es provisional
                Fecha_creacion = DateTime.Now
            };

          await _repositoryCentroC.SaveCentro(centroCosto);
        }

        //llamamos al metodo Actualizar
        public async Task<bool> Update(CentroCRequest centroCRequest)
        {
            return await _repositoryCentroC.UpdateCentro(centroCRequest);
        }
    }
}
