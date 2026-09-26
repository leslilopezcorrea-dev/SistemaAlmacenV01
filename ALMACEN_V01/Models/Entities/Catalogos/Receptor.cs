using ALMACEN_V01.Models.Entities.Movimientos;

namespace ALMACEN_V01.Models.Entities.Catalogos
{
    public class Receptor
    {
        public int Id { get; set; } 
        public string Nombre { get; set; }
        public string? Area { get; set; }   
        public bool Activo  { get; set; }

        public int? Usuario_creacion_id { get; set; }
        public DateTime? Fecha_creacion { get; set; }
        public int? Usuario_modificacion_id { get; set; }
        public DateTime? Fecha_modificacion { get; set; }


        public virtual ICollection<Salida> salida { get; set; } = new List<Salida>();
    }
}
