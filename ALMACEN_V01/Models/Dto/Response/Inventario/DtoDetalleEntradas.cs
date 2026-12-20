namespace ALMACEN_V01.Models.Dto.Response.Inventario
{
    public class DtoDetalleEntradas
    {
       
        public string Factura { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Cantidad { get; set; }

        public decimal Disponible { get; set; }

        public decimal PrecioUnitario { get; set; }

        public decimal Importe { get; set; }
    }
}
