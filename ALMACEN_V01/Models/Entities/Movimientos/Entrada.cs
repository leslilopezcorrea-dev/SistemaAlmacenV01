using ALMACEN_V01.Models.Entities.Catalogos;

namespace ALMACEN_V01.Models.Entities.Movimientos
{
    public class Entrada
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }

        public int ProveedorId {  get; set; }
        public Proveedor Proveedor { get; set; }
       
        public string NoFactura { get; set; }
        public string? Notas {  get; set; }

        public int? Usuario_creacion_id { get; set; }
        public DateTime? Fecha_creacion { get; set; }

        public int? Usuario_modificacion_id { get; set; }
        public DateTime? Fecha_modificacion { get; set; }

        public virtual ICollection<DetalleEntrada> DetalleEntradas { get; set; } = new List<DetalleEntrada>();
        public virtual ICollection<DetalleSalida> DetalleSalidas { get; set; } = new List<DetalleSalida>();
    }
}
