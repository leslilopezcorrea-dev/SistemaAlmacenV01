using System.ComponentModel.DataAnnotations;

namespace ALMACEN_V01.Models.Dto.Request.Ubicacion
{
    public class UbicacionRequest
    {

        public int Id { get; set; }
        [Required(ErrorMessage = "El estante es obligatorio")]
        public string Estante { get; set; }
        [Required(ErrorMessage = "El nivel es obligatorio")]
        public string Nivel { get; set; }
        public string? Descripcion { get; set; }
        public bool Activa { get; set; }
    }
}
