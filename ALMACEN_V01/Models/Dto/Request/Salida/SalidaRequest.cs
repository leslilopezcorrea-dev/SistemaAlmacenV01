using System.ComponentModel.DataAnnotations;

namespace ALMACEN_V01.Models.Dto.Request.Salida
{
    public class SalidaRequest
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "La fecha es obligatoria")]
        public DateTime Fecha { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "El receptor es obligatorio")]
        public int ReceptorId { get; set; }
        public string? Descripcion { get; set; }

        public List<DetalleSalidaRequest > DetalleSalida { get; set; }  = new List<DetalleSalidaRequest>();
        public List<int>? IdEliminados { get; set; }= new List<int>();

    }
}
