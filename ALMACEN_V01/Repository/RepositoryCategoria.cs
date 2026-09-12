using ALMACEN_V01.Data;
using ALMACEN_V01.Models.Dto.Request.Categoria;
using ALMACEN_V01.Models.Dto.Response;
using ALMACEN_V01.Models.Dto.Response.Categoria;
using ALMACEN_V01.Models.Entities.Catalogos;
using Microsoft.EntityFrameworkCore;

namespace ALMACEN_V01.Repository
{
    public class RepositoryCategoria
    {
        private readonly AlmacenSistemaContext _context;

        public RepositoryCategoria(AlmacenSistemaContext context)
        {
            _context = context;
        }

        public async Task< List<DtoCategoria>> GetCategorias()
        {

            return await _context.Categoria.Select(c => new DtoCategoria
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Descripcion = c.Descripcion,
                Activa = c.Activa,


            }).ToListAsync();


        }

        public async Task SaveCategoria(Categoria categoria)
        {
           _context.Categoria.Add(categoria);
            await _context.SaveChangesAsync();  
        }

        public async Task<bool> UpdateCategoria(CategoriaRequest categoriaRequest)
        {
            var Categoria= await _context.Categoria.FirstOrDefaultAsync(c=> c.Id==categoriaRequest.Id);

            if (Categoria == null) 
            {
                return false;
            
            }


            Categoria.Nombre = categoriaRequest.Nombre;
            Categoria.Descripcion = categoriaRequest.Descripcion;
            Categoria.Activa = categoriaRequest.Activa;
            Categoria.Fecha_modificacion = DateTime.Now;
            Categoria.Usuario_modificacion_id = 1;
               

            

            await _context.SaveChangesAsync();  
            return true;

        }


        public async Task<List<DropDownDto>>GetDropCategoria()
        {
            return await _context.Categoria.Select(c => new DropDownDto
            {
                Value = c.Id.ToString(),
                Text = c.Nombre
            }).ToListAsync();
        }



    }
}
