using System.ComponentModel.DataAnnotations;

namespace ALMACEN_V01.Models.Dto.Request.Receptor
{
    public class ReceptorRequest
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }  
        public string? Area {  get; set; }
        public bool Activo { get; set; }




    }




}
