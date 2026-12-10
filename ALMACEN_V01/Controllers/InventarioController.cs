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

        [HttpGet]
        public async Task<IActionResult>Get()
        {
            return Json(await _serviceInventario.Get());    
        }
    }
}
