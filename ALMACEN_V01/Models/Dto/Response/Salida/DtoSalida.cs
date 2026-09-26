namespace ALMACEN_V01.Models.Dto.Response.Salida
{
    public class DtoSalida
    {

        public int Id { get; set; }
        public DateTime Fecha { get; set; }

        public int ReceptorId { get; set; }
        public string Receptor {  get; set; }
        
        public string? Descripcion { get; set; }




    }
}
