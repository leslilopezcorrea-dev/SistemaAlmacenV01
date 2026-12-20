using ALMACEN_V01.Models.Entities.Catalogos;

namespace ALMACEN_V01.Models.Entities.Movimientos
{
    public class DetalleSalida
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public Producto Producto    { get; set; }

        public int SalidaId { get; set; }
        public Salida Salida { get; set; }

        public int DetalleEntradaId { get; set; }
        public DetalleEntrada DetalleEntrada { get; set; }


        public int EntradaId { get; set; }
        public Entrada Entrada { get; set; }

        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }

        public int UbicacionId { get; set; }
        public Ubicacion Ubicacion  { get; set; }

        public int? MaquinaId { get; set; }
        public Maquina Maquina  { get; set; }

        public int CentroId { get; set; }
        public CentroDeCosto Centro { get; set; }

        public int? Usuario_creacion_id { get; set; }
        public DateTime? Fecha_creacion { get; set; }

        public int? Usuario_modificacion_id { get; set; }
        public DateTime? Fecha_modificacion { get; set; }

    }
}
