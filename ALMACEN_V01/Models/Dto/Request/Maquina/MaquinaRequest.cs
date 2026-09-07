using System.ComponentModel.DataAnnotations;

namespace ALMACEN_V01.Models.Dto.Request.Maquina
{
    public class MaquinaRequest
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El No. Economico es obligatorio")]
        public string NoEconomico { get; set; }
        [Required(ErrorMessage = "El Modelo es obligatorio")]
        public string Modelo { get; set; }  
        public string? Serie { get; set; }
        public bool Activa { get; set; }

        



    }
}
