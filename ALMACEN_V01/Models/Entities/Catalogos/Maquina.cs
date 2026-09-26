using ALMACEN_V01.Models.Entities.Movimientos;

namespace ALMACEN_V01.Models.Entities.Catalogos
{
    public class Maquina
    {

        public int Id { get; set; }
        public string NoEconomico { get; set; }
        public string Modelo { get; set; }
        public string? Serie { get; set; }
        public bool Activa { get; set; }


        public int? Usuario_creacion_id { get; set; }
        public DateTime? Fecha_creacion { get; set; }
        public int? Usuario_modificacion_id { get; set; }
        public DateTime? Fecha_modificacion { get; set; }

        public virtual ICollection<DetalleSalida> DetalleSalidas { get; set; } = new List<DetalleSalida>();
    }
}
