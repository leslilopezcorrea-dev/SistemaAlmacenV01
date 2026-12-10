namespace ALMACEN_V01.Models.Dto.Response.Inventario
{
    public class DtoInventario
    {
        public int Id { get; set; }
        //  public int EntradaId { get; set; }
        public int ProductoId { get; set; }
        public string Producto { get; set; }
        //public int UbicacionId { get; set; }
        public decimal Cantidad { get; set; }

        public decimal Importe { get; set; }
    }
}
