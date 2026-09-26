using ALMACEN_V01.Models.Dto.Response.Entrada;

namespace ALMACEN_V01.Models.Dto.Response.Salida
{
    public class DtoSalidasDetalles
    {


        public int Id { get; set; }
        public DateTime Fecha { get; set; }

        public int ReceptorId { get; set; }
        public string Receptor { get; set; }

        public string? Descripcion { get; set; }


        public List<DtoSDetalles> Detalles{ get; set; }

    }
}
