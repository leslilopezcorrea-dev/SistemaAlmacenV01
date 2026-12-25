using ALMACEN_V01.Models.Dto.Request.Usuario;
using ALMACEN_V01.Models.Dto.Response;
using ALMACEN_V01.Models.Dto.Response.Usuario;
using ALMACEN_V01.Models.Entities.Catalogos;
using ALMACEN_V01.Repository;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ALMACEN_V01.Services
{
    public class ServiceUsuario
    {
        public readonly RepositoryUsuario _repositoryUsuario;
        public readonly RepositoryRol _repositoryrol;

        public ServiceUsuario (RepositoryUsuario repositoryUsuario, RepositoryRol repositoryRol)
        {
            _repositoryUsuario = repositoryUsuario;
            _repositoryrol = repositoryRol;
        }

        //traemos los datos de la base de datos
        public async Task<List<DtoUsuario>> Get()
        {
          return await  _repositoryUsuario.GetUsuarios();
        }


        //creamos el objeto
        public async Task<bool> Save(UsuarioRequest usuarioRequest)
        {

            var Existe =  await _repositoryUsuario.ExisteUsuario(usuarioRequest.Nombre);

            if(Existe)
            {
                return false;
            }
            Usuario usuario = new Usuario()
            {
                Nombre = usuarioRequest.Nombre,
                Rol_id=usuarioRequest.Rol_id,
                Activo= usuarioRequest.Activo,
                UsuarioCreacionId= 1,
                FechaCreacion= DateTime.Now,

            };


           await _repositoryUsuario.SaveUsuario(usuario);
            return true;
        }
  
        //llamamos al metodo
        public async Task<bool> Update(int Id, UsuarioRequest usuarioRequest)
        {
          return  await  _repositoryUsuario.UpdateUsuario(Id, usuarioRequest);
        }

        //llamamos al metodo
        public async Task<bool> UpdatePassword(NuevaContraseñaRequest nuevaContraseñaRequest)
        {
            if( nuevaContraseñaRequest.Password1 != nuevaContraseñaRequest.Password2)
            {
                return false;
            }
         
               await  _repositoryUsuario.Password(nuevaContraseñaRequest);
            return true;    
        }



        //Drops
        public async Task<List<DropDownDto>> GetDrownRol()
        {
            return await _repositoryrol.GetDropRol();

        }
    }
}
