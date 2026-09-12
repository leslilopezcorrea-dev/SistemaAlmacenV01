namespace ALMACEN_V01.Models.Dto.Response.Entrada
{
    public class DtoEntradaDetalles
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public int ProveedorId { get; set; }
        public string Proveedor { get; set; }
        public string NoFactura { get; set; }
        public string? Notas { get; set; }

        public List<DtoDetalles> Detalles { get; set; }
    }
}
