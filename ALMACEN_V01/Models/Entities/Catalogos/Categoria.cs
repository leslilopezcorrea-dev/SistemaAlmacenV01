namespace ALMACEN_V01.Models.Entities.Catalogos
{
    public class Categoria
    {
        public int Id { get; set; } 
        public string Nombre { get; set; } = null!;
        public string? Descripcion { get; set; }
        public bool Activa { get; set; }

        public int? Usuario_creacion_id { get; set; }
        public DateTime? Fecha_creacion { get; set; }
        public int? Usuario_modificacion_id { get; set; }
        public DateTime? Fecha_modificacion { get; set; }

        public virtual ICollection<Producto> Productos { get; set; }= new List<Producto>();

        //modalDetalleCat

    }
}
