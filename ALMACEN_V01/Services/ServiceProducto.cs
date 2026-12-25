using ALMACEN_V01.Data;
using ALMACEN_V01.Models.Dto.Request.Producto;
using ALMACEN_V01.Models.Dto.Response;
using ALMACEN_V01.Models.Dto.Response.Producto;
using ALMACEN_V01.Models.Entities.Catalogos;
using ALMACEN_V01.Repository;

namespace ALMACEN_V01.Services
{
    public class ServiceProducto
    {
        private readonly RepositoryProducto _repositoryProducto ;
        private readonly RepositoryCategoria _repositoryCategoria;
        private readonly RepositoryTipoInventario _repositoryTipoInventario;

        public ServiceProducto(RepositoryProducto repositoryProducto, RepositoryCategoria repositoryCategoria, RepositoryTipoInventario repositoryTipoInventario)
        {
            _repositoryProducto = repositoryProducto ;  
            _repositoryCategoria = repositoryCategoria ;
            _repositoryTipoInventario = repositoryTipoInventario ;
        }

        //llamamos al metodo que esta en el repositorio
        public async Task<List<DtoProducto>>Get()
        {
          return  await _repositoryProducto.GetProducto();
        }

        
       //Creamos el objeto
        public async Task Save(ProductoRequest productoRequest)
        {
            Producto producto = new Producto()
            {
                Id= productoRequest.Id,
                Nombre= productoRequest.Nombre,
                Codigo= productoRequest.Codigo,
                UnidadMedida=productoRequest.UnidadMedida,
                CategoriaId= productoRequest.CategoriaId,
                TipoInventarioId=productoRequest.TipoInventarioId,
                Activo= productoRequest.Activo,
                Usuario_creacion_id=1,
                Fecha_creacion=DateTime.Now,
            };

            await _repositoryProducto.SaveProducto(producto);    
        }


        //llamamos al metodo
        public async Task<bool>Update(ProductoRequest productoRequest)
        {
            return await _repositoryProducto.UpdateProducto(productoRequest);

        }


        //Drops
        public async Task<List<DropDownDto>> GetDropCategoria()
        {
            return await _repositoryCategoria.GetDropCategoria();
        }





        public async Task<List<DropDownDto>> GetDropInventario()
        {
           return await _repositoryTipoInventario.GetDropInventario();  
        }
    }
}
