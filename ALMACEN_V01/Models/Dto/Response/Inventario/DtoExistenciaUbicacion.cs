namespace ALMACEN_V01.Models.Dto.Response.Inventario
{
    public class DtoExistenciaUbicacion
    {
        public string Producto { get; set; }

        public int ProductoId { get; set; }
        public string Ubicacion { get; set; }
        public int? UbicacionId { get; set; }
        public int Entradas { get; set; }

        public decimal Cantidad { get; set; }
        public decimal Importe { get; set; }



    }



    
}
