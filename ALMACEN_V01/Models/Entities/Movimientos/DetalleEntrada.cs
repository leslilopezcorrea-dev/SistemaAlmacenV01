using ALMACEN_V01.Models.Entities.Catalogos;

namespace ALMACEN_V01.Models.Entities.Movimientos
{
    public class DetalleEntrada
    {
        public int Id { get; set; }

        public int EntradaId { get; set; }
        public Entrada Entrada { get; set; }

        public int ProductoId { get; set; }
        public Producto Producto { get; set; }

        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }

        public int UbicacionId { get; set; }
        public Ubicacion Ubicacion { get; set; }


        public int? Usuario_creacion_id { get; set; }
        public DateTime? Fecha_creacion { get; set; }
        public int? Usuario_modificacion_id { get; set; }
        public DateTime? Fecha_modificacion { get; set; }




       


    }
}
