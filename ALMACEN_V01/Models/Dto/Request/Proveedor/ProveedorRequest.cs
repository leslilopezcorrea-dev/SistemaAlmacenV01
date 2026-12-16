using System.ComponentModel.DataAnnotations;

namespace ALMACEN_V01.Models.Dto.Request.Proveedor
{
    public class ProveedorRequest
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [StringLength(10, ErrorMessage = "El teléfono no puede superar los 10 caracteres")]
        public string Telefono { get; set; }

        public string? Direccion { get; set; }
        public bool Activo { get; set; }
    }
}
