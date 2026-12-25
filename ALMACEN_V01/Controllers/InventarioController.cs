using ALMACEN_V01.Services;
using Microsoft.AspNetCore.Mvc;

namespace ALMACEN_V01.Controllers
{
    public class InventarioController : Controller
    {
        private readonly ServiceInventario _serviceInventario;

        public InventarioController(ServiceInventario serviceInventario)
        {
            _serviceInventario = serviceInventario;

        }
        public IActionResult Index()
        {
            return View();
        }


        //GET
        [HttpGet]
        public async Task<IActionResult>Get()
        {
            return Json(await _serviceInventario.Get());    
        }


        //GET KPIS
        [HttpGet]
        public async Task<IActionResult> GetKpis()
        {
            return Json(await _serviceInventario.GetKpis());
        }

        //GET DETALLE PRODUCTO
        [HttpGet]
        public async Task<IActionResult> GetDetalleProducto(int ProductoId, int? UbicacionId)
        {
            return Json(await _serviceInventario.GetDetallesProducto(ProductoId, UbicacionId));
        }

        //GET KARDEX
        [HttpGet]
        public async Task<IActionResult> GetKardex(int ProductoId, int? Mes, int? Anio, int? UbicacionId)
        {
            return Json(await _serviceInventario.GetKardexProducto(ProductoId,Mes, Anio, UbicacionId));
        }


        [HttpGet]
        public async Task<IActionResult> GetAnioInicialKardex(int productoId)
        {
            var anio = await _serviceInventario.GetAnioInicialKardex(productoId);

            return Ok(anio);
        }

        //GET ENTRADAS
        [HttpGet]
        public async Task<IActionResult> GetEntradas(int ProductoId, int UbicacionId)
        {
            return Json(await _serviceInventario.GetDetallesEntradas(ProductoId,UbicacionId));
        }


        //DROP
        [HttpGet]
        public async Task<IActionResult> GetDropUbicacion()
        {
            return Json(await _serviceInventario.DropUbicacion());
        }






    }
}
