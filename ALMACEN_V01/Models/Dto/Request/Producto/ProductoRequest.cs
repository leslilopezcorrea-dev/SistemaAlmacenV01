using System.ComponentModel.DataAnnotations;

namespace ALMACEN_V01.Models.Dto.Request.Producto
{
    public class ProductoRequest
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre del producto es obligatorio")]
        public string Nombre { get; set; }
        public string? Codigo { get; set; }
        [Required(ErrorMessage = "La unidad de medida es obligatoria")]
        public string UnidadMedida { get; set; }
        [Required(ErrorMessage = "La categoria es obligatoria")]
        public int CategoriaId  { get; set; }
        [Required(ErrorMessage = "El inventario es obligatorio")]
        public int TipoInventarioId { get; set; }
        public bool Activo {  get; set; }   
    }
}
