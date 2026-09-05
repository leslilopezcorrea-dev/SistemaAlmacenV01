namespace ALMACEN_V01.Models.Dto.Request.Ubicacion
{
    public class UbicacionRequest
    {

        public int Id { get; set; }
        public string Estante { get; set; }
        public string Nivel { get; set; }
        public string? Descripcion { get; set; }
        public bool Activa { get; set; }
    }
}
