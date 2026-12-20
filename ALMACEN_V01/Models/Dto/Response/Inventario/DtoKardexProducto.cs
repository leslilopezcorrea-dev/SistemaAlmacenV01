namespace ALMACEN_V01.Models.Dto.Response.Inventario
{
    public class DtoKardexProducto
    {

        public DateTime Fecha { get; set; }
        public string TipoMovimiento { get; set; }
        public string Referencia { get; set; }
        public string Ubicacion { get; set; }
        public decimal Entrada { get; set; }
        public decimal Salida { get; set; }

        public decimal PrecioUnitario { get; set; }

        public decimal Importe { get; set; }

        public decimal Existencia {  get; set; }

    }
}
