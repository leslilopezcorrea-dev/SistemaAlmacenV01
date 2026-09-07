namespace ALMACEN_V01.Models.Dto.Response.Producto
{
    public class DtoProducto
    {

        public int Id { get; set; } 
        public string Nombre { get; set; }
        public string? Codigo { get; set; }
        public string UnidadMedida { get; set; }
        public int CategoriaId { get; set; }
        public string Categoria {  get; set; }  
        public int TipoInventarioId   { get; set; }
        public string TipoInventario { get; set; }  

        public bool Activo { get; set; }    



    }
}
