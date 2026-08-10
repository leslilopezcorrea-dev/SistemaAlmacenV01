using ALMACEN_V01.Data;
using ALMACEN_V01.Models.Dto.Request;
using ALMACEN_V01.Models.Dto.Response;
using ALMACEN_V01.Models.Entities;

namespace ALMACEN_V01.Repository
{
    public class RepositoryUsuario
    {

        private readonly AlmacenSistemaContext _context;
        public RepositoryUsuario(AlmacenSistemaContext context)
        {
            _context = context;
        }


        public List<DtoUsuario> GetUsuarios() 
        {
           

            var usuarios = _context.Usuarios.Select(u => new DtoUsuario
            {
                Id = u.Id,
                Nombre = u.Nombre,
                Activo=u.Activo,
                Rol_Id = u.Rol_id,
                Rol = u.Rol.Nombre


            }).ToList();

            return usuarios;

        }


        public void SaveUsuario(Usuario usuario) 
        {
        
           _context.Usuarios.Add(usuario);
            _context.SaveChanges();
        
        
        }


        public void UpdateUsuario(int Id, UsuarioRequest usuarioRequest)
        {


            var Usuario = _context.Usuarios.FirstOrDefault(i => i.Id == Id);

            if (Usuario == null) 
            {
                return;
            
            }


            Usuario.Nombre= usuarioRequest.Nombre;
            Usuario.Rol_id = usuarioRequest.Rol_id;
            Usuario.Activo= usuarioRequest.Activo;

            //Modificar con el id de las seciones
            Usuario.UsuarioModificacionId = 1;
            Usuario.FechaModificacion = DateTime.Now;
            _context.SaveChanges();


        }

        public void Password(NuevaContraseñaRequest nuevaContraseñaRequest)
        {


            var UsuarioId = _context.Usuarios.FirstOrDefault(i => i.Id == nuevaContraseñaRequest.Id);

            if (UsuarioId == null)
            {
                return;

            }


            UsuarioId.Contrasena = nuevaContraseñaRequest.Password1;
            _context.SaveChanges();


        }

    }
}
