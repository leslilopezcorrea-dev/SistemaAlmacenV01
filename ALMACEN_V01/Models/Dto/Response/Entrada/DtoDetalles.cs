namespace ALMACEN_V01.Models.Dto.Response.Entrada
{
    public class DtoDetalles
    {

        public int Id { get; set; }
        public int EntradaId { get; set; }
        public int ProductoId { get; set; }
        public string Producto { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int UbicacionId { get; set; }
        public string Ubicacion { get; set; }
    }
}
