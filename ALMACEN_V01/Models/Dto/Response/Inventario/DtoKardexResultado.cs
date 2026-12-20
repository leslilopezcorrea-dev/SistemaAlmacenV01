namespace ALMACEN_V01.Models.Dto.Response.Inventario
{
    public class DtoKardexResultado
    {

        public int Mes { get; set; }
        public int Anio { get; set; }

        public List<DtoKardexProducto> Movimientos { get; set; }
            = new List<DtoKardexProducto>();
    }
}
