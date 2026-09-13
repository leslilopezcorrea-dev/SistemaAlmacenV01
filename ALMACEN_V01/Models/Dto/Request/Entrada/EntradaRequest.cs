using ALMACEN_V01.Models.Entities;

namespace ALMACEN_V01.Models.Dto.Request.Entrada
{
    public class EntradaRequest
    {

        public int Id { get; set; } 
        public DateTime Fecha { get; set; }   
        public int ProveedorId { get; set; }
        public string NoFactura { get; set; }   
        public string Notas {  get; set; }

        public List<DetalleEntradaRequest> DetalleEntradas { get; set; }
         = new List<DetalleEntradaRequest>();

        public List<int> IdEliminados { get; set; }
         = new List<int>();


    }
}
