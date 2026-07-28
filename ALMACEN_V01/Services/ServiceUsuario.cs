using ALMACEN_V01.Repository;

namespace ALMACEN_V01.Services
{
    public class ServiceUsuario
    {
        public readonly RepositoryUsuario _repositoruUsuario;

        public ServiceUsuario (RepositoryUsuario repositoryUsuario )
        {
            _repositoruUsuario = repositoryUsuario;
        }

       
    }
}
