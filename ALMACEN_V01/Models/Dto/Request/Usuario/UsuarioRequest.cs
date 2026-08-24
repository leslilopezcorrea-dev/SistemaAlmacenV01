using System.ComponentModel.DataAnnotations;

namespace ALMACEN_V01.Models.Dto.Request.Usuario
{
    public class UsuarioRequest
    {
        [Required(ErrorMessage ="El nombre de usuario es obligatorio")]
        [StringLength(50,ErrorMessage ="El nombre no puede superar los 50 caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage ="Debes seleccionar un rol")]
        public int Rol_id { get; set; } 
        public bool Activo { get; set; }    
        


    }
}
