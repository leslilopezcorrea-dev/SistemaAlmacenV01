using ALMACEN_V01.Models.Dto.Request.Categoria;
using ALMACEN_V01.Models.Dto.Response.Categoria;
using ALMACEN_V01.Models.Entities.Catalogos;
using ALMACEN_V01.Repository;

namespace ALMACEN_V01.Services
{
    public class ServiceCategoria
    {
        private readonly RepositoryCategoria _repositoryCategoria;

        public ServiceCategoria(RepositoryCategoria repositoryCategoria) 
        {
            _repositoryCategoria = repositoryCategoria;
        
        }



        public async Task<List<DtoCategoria>>Get()
        {
           return  await _repositoryCategoria.GetCategorias();
        }

        public async Task Save( CategoriaRequest categoriaRequest)
        {
            Categoria categoria = new Categoria
            {
                Nombre = categoriaRequest.Nombre,
                Descripcion=categoriaRequest.Descripcion,
                Activa=categoriaRequest.Activa,
                Fecha_creacion = DateTime.Now,
                Usuario_creacion_id = 1,
            };

            await _repositoryCategoria.SaveCategoria(categoria);
        }

        public async Task<bool> Update(CategoriaRequest categoriaRequest)
        {
          return  await _repositoryCategoria.UpdateCategoria(categoriaRequest);
        }

    }
}
