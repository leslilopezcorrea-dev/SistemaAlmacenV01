using ALMACEN_V01.Models.Entities.Catalogos;
using Microsoft.EntityFrameworkCore;

namespace ALMACEN_V01.Models.Entities.Inventario
{
    public class InventarioStock
    {
        public int Id { get; set; }
      //  public int EntradaId { get; set; }
        public int ProductoId { get; set; }
        //public int UbicacionId { get; set; }


        [Precision(18, 2)]
        public decimal Cantidad { get; set; }


        [Precision(18, 2)]
        public decimal Importe { get; set; }

        public DateTime? FechaActualizacion { get; set; }

        public int? UsuarioActualizacionId { get; set; }


        public virtual Producto Producto { get; set; }
      
    }
}
