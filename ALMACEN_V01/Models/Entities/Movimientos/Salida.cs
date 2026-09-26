using ALMACEN_V01.Models.Entities.Catalogos;

namespace ALMACEN_V01.Models.Entities.Movimientos
{
    public class Salida
    {
        public int Id { get; set; } 
        public DateTime Fecha { get; set; }
        
        public int ReceptorId { get; set; }
        public Receptor Receptor { get; set; }
        public string? Descripcion {  get; set; }


        public int? Usuario_creacion_id { get; set; }
        public DateTime? Fecha_creacion { get; set; }

        public int? Usuario_modificacion_id { get; set; }
        public DateTime? Fecha_modificacion { get; set; }

        public virtual ICollection<DetalleSalida> DetalleSalidas { get; set; } = new List<DetalleSalida>();

    }
}
