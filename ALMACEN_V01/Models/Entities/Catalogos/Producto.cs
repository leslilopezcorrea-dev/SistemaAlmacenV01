using ALMACEN_V01.Models.Entities.Movimientos;
using ALMACEN_V01.Models.Entities.Inventario;

namespace ALMACEN_V01.Models.Entities.Catalogos
{
    public class Producto
    {
        public int Id { get; set; } 
        public string Nombre { get; set; }
        public string? Codigo { get; set; }
        public string UnidadMedida  { get; set; }
        public int CategoriaId { get; set; }
        public int TipoInventarioId { get; set; }   
        public bool Activo { get; set; }

        public int? Usuario_creacion_id { get; set; }
        public DateTime? Fecha_creacion { get; set; }

        public int? Usuario_modificacion_id { get; set; }
        public DateTime? Fecha_modificacion { get; set; }


        public virtual Categoria Categoria { get; set; }
        public virtual TipoInventario TipoInventario { get; set; }

        public virtual ICollection<DetalleEntrada> DetalleEntradas { get; set; } = new List<DetalleEntrada>();
        public virtual ICollection<DetalleSalida> DetalleSalidas { get; set; } = new List<DetalleSalida>();
        public virtual ICollection<InventarioStock> Inventarios { get; set; } = new List<InventarioStock>();

    }
}
