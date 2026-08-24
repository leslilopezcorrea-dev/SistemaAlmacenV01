namespace ALMACEN_V01.Models.Dto.Response.Usuario
{
    public class DtoUsuario
    {

        public int Id { get; set; } 
        public string Nombre { get; set; }
        public bool Activo { get; set; }
        public int Rol_Id { get; set; }
        public string Rol{ get; set; }
            
    }
}
