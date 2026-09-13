using System.Reflection.Metadata;

namespace ALMACEN_V01.Models.Dto.Request.Entrada
{
    public class DetalleEntradaRequest
    {
        public int ProductoId { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int UbicacionId { get; set; }
    }
}



