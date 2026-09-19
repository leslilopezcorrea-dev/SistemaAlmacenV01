using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;

namespace ALMACEN_V01.Models.Dto.Request.Entrada
{
    public class DetalleEntradaRequest
    {
        public int  Id { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "El producto es obligatorio")]
        public int ProductoId { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public decimal Cantidad { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal PrecioUnitario { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La ubicación es obligatoria")]
        public int UbicacionId { get; set; }
    }
}



