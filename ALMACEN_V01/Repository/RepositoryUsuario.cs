using ALMACEN_V01.Data;
using ALMACEN_V01.Models.Dto.Request.Usuario;
using ALMACEN_V01.Models.Dto.Response.Usuario;
using ALMACEN_V01.Models.Entities.Catalogos;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace ALMACEN_V01.Repository
{
    public class RepositoryUsuario
    {

        private readonly AlmacenSistemaContext _context;
        public RepositoryUsuario(AlmacenSistemaContext context)
        {
            _context = context;
        }


        //traemos los datos de la base
        public async Task<List<DtoUsuario>> GetUsuarios() 
        {


            return await _context.Usuarios.Select(u => new DtoUsuario
            {
                Id = u.Id,
                Nombre = u.Nombre,
                Activo=u.Activo,
                Rol_Id = u.Rol_id,
                Rol = u.Rol.Nombre


            }).ToListAsync();

          

        }

        //guardamos usuario
        public  async Task SaveUsuario(Usuario usuario) 
        {
        
          _context.Usuarios.Add(usuario);
          await  _context.SaveChangesAsync();
        
        
        }




        //Actualizamos usuario
        public async Task<bool> UpdateUsuario(int Id, UsuarioRequest usuarioRequest)
        {

           
            var Usuario = await _context.Usuarios.FirstOrDefaultAsync(i => i.Id == Id);

            if (Usuario == null) 
            {
                return false;
            
            }


            Usuario.Nombre= usuarioRequest.Nombre;
            Usuario.Rol_id = usuarioRequest.Rol_id;
            Usuario.Activo= usuarioRequest.Activo;

            //Modificar con el id de las seciones
            Usuario.UsuarioModificacionId = 1;
            Usuario.FechaModificacion = DateTime.Now;
           await  _context.SaveChangesAsync();
            return true;

        }

        //Cambiamos 
        public async Task< bool> Password(NuevaContraseñaRequest nuevaContraseñaRequest)
        {


            var UsuarioId = await _context.Usuarios.FirstOrDefaultAsync(i => i.Id == nuevaContraseñaRequest.Id);

            if (UsuarioId == null)
            {
                return false;

            }


            UsuarioId.Contrasena = nuevaContraseñaRequest.Password1;
           await _context.SaveChangesAsync();
            return true;


        }



        //VALIDACIONES

        public async Task<bool> ExisteUsuario(string nombre)
        {
            return await _context.Usuarios.AnyAsync(n=>n.Nombre==nombre);

            
        }

    }
}
