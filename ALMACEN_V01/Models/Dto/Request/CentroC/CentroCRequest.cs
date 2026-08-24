using System.ComponentModel.DataAnnotations;

namespace ALMACEN_V01.Models.Dto.Request.CentroC
{
    public class CentroCRequest
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }  
        public string? Descripcion { get; set; }
        public bool Activo { get; set; }    
    }
}
