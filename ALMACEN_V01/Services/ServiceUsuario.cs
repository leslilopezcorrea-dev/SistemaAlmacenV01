using ALMACEN_V01.Models.Dto.Request;
using ALMACEN_V01.Models.Dto.Response;
using ALMACEN_V01.Models.Entities;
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


        public List<DtoUsuario> Get()
        {
          return _repositoryUsuario.GetUsuarios();
        }

        public void Save(UsuarioRequest usuarioRequest)
        {
            Usuario usuario = new Usuario()
            {
                Nombre = usuarioRequest.Nombre,
                Rol_id=usuarioRequest.Rol_id,
                Activo= usuarioRequest.Activo,
                UsuarioCreacionId= 1,
                FechaCreacion= DateTime.Now,

            };


            _repositoryUsuario.SaveUsuario(usuario);
        }
        

        public List<DropDownDto>GetDrownRol()
        {
            return _repositoryrol.GetDropRol();    
           
        }

        public void Update(int Id, UsuarioRequest usuarioRequest)
        {
            _repositoryUsuario.UpdateUsuario(Id, usuarioRequest);
        }

        public void UpdatePassword(NuevaContraseñaRequest nuevaContraseñaRequest)
        {
            if( nuevaContraseñaRequest.Password1 != nuevaContraseñaRequest.Password2)
            {
                return;
            }
            _repositoryUsuario.Password(nuevaContraseñaRequest);
        }

    }
}
