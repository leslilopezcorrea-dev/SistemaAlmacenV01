using ALMACEN_V01.Models.Entities.Movimientos;
using System.Globalization;

namespace ALMACEN_V01.Models.Entities.Catalogos
{
    public class Ubicacion
    {
        public int Id { get; set; } 
        public string Estante { get; set; }
        public string Nivel { get; set; }
        public string? Descripcion { get; set; }
        public bool Activa { get; set; }


        public int? Usuario_creacion_id { get; set; }
        public DateTime? Fecha_creacion { get; set; }
        public int? Usuario_modificacion_id { get; set; }
        public DateTime? Fecha_modificacion { get; set; }

        public virtual ICollection<DetalleEntrada> DetalleEntradas { get; set; } = new List<DetalleEntrada>();
        public virtual ICollection<DetalleSalida> DetalleSalidas { get; set; } = new List<DetalleSalida>();
    }
}
