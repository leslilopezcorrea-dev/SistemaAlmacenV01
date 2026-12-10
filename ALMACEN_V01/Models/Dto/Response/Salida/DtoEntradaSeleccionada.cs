namespace ALMACEN_V01.Models.Dto.Response.Salida
{
    public class DtoEntradaSeleccionada
    {
        public int Id { get; set; }
        public int DetalleEntradaId { get; set; }
        public DateTime Fecha { get; set; }
        public string Producto { get; set; }
        public int ProductoId { get; set; }
        public int ProveedorId { get; set; }
        public string Proveedor {  get; set; }
        public string Ubicacion { get; set; }
        public int UbicacionId { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Disponible { get; set; } 
    }
}
