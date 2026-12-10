using System.ComponentModel.DataAnnotations;

namespace ALMACEN_V01.Models.Dto.Request.Salida
{
    public class DetalleSalidaRequest
    {
        public int Id { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "La entrada debe ser obligatoria")]
        public int EntradaId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "El producto deber ser obligatorio")]
        public int ProductoId { get; set; }


       // [Range(0, int.MaxValue, ErrorMessage = "El id detalle entrada deber ser obligatorio")]

        public int DetalleEntradaId { get; set; }



        // [Range(0.01, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public decimal Cantidad { get; set; }
       // [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal PrecioUnitario { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "El centro debe ser obligatorio")]
        public int CentroId { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "La máquina debe ser obligatorio")]
        public int MaquinaId { get;set; }
        [Range(1, int.MaxValue, ErrorMessage = "La ubicación debe ser obligatorio")]
        public int UbicacionId { get; set; }





    }
}
