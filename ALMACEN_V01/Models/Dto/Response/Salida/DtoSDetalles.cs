using ALMACEN_V01.Models.Entities.Catalogos;

namespace ALMACEN_V01.Models.Dto.Response.Salida
{
    public class DtoSDetalles
    {

        public int Id { get; set; }
        public int ProductoId { get; set; }
        public string Producto { get; set; }

        //public int SalidaId { get; set; }

        public int DetalleEntradaId { get; set; } 

        public string Salida { get; set; }
        public int EntradaId { get; set; }
        public string Factura { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int UbicacionId { get; set; }
        public string Ubicacion { get; set; }
        public int? MaquinaId { get; set; }
        public string Maquina { get; set; }
        public int CentroId { get; set; }
        public string Centro { get; set; }
    }
}
