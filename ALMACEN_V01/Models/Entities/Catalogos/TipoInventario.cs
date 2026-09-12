namespace ALMACEN_V01.Models.Entities.Catalogos
{
    public class TipoInventario
    {
        public int Id { get; set; } 
        public string Nombre { get; set; }  
        public string? Descripcion { get; set; } 
        public bool Activo { get; set; }

        public int Usuario_creacion_id { get; set; }
        public DateTime? Fecha_creacion { get; set; }

        public int Usuario_modificacion_id { get; set; }
        public DateTime? Fecha_modificacion { get; set; }

        public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();



    }
}
