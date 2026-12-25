using ALMACEN_V01.Models.Dto.Request.Proveedor;
using ALMACEN_V01.Models.Dto.Response.Proveedor;
using ALMACEN_V01.Models.Entities.Catalogos;
using ALMACEN_V01.Repository;

namespace ALMACEN_V01.Services
{
    public class ServiceProveedor
    {
        private readonly RepositoryProveedor _repositoryProveedor;

        public ServiceProveedor(RepositoryProveedor repositoryProveedor)
        {

            _repositoryProveedor = repositoryProveedor;
        }

        //llamamos al metodo que esta en el repositorio
        public async Task<List<DtoProveedor>> Get()
        {
        return  await  _repositoryProveedor.GetProveedor();
        }


        //Creamos el objeto
        public async Task Save(ProveedorRequest proveedorRequest)
        {
            Proveedor proveedor = new Proveedor()
            {
                Nombre=proveedorRequest.Nombre,
                Telefono=proveedorRequest.Telefono,
                Direccion=proveedorRequest.Direccion,
                Activo= proveedorRequest.Activo,
                Fecha_creacion = DateTime.Now,
                Usuario_creacion_id = 1,
            };

           await _repositoryProveedor.SaveProveedor(proveedor);
        }

        //llamamos al metodo 
        public async Task<bool> Update(ProveedorRequest proveedorRequest)
        {
         return await _repositoryProveedor.UpdateProveedor(proveedorRequest);

        }


        

    }
}
