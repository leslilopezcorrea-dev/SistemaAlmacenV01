namespace ALMACEN_V01.Models.Dto.Request.Maquina
{
    public class MaquinaRequest
    {
        public int Id { get; set; } 
        public string NoEconomico { get; set; } 
        public string Modelo { get; set; }  
        public string? Serie { get; set; }
        public bool Activa { get; set; }

        



    }
}
