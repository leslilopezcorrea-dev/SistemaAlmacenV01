using Microsoft.Identity.Client;

namespace ALMACEN_V01.Models.Dto.Response.TipoInventario
{
    public class DtoTipoInventario
    {
        public int Id { get; set; }
        public string Nombre { get; set; }  
        public string? Descripcion { get; set; }
        public bool Activo { get; set; }    

    }
}
