using ALMACEN_V01.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace ALMACEN_V01.Models.Dto.Request.Entrada
{
    public class EntradaRequest
    {

        public int Id { get; set; }
        [Required(ErrorMessage = "La fecha es obligatoria")]
        public DateTime Fecha { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "El proveedor es obligatorio")]
        public int ProveedorId { get; set; }
        [Required(ErrorMessage = "El No. factura es obligatorio")]
        public string NoFactura { get; set; } = string.Empty;

        public string? Notas {  get; set; }

        public List<DetalleEntradaRequest> DetalleEntradas { get; set; }
         = new List<DetalleEntradaRequest>();

        public List<int> IdEliminados { get; set; }
         = new List<int>();


    }
}
