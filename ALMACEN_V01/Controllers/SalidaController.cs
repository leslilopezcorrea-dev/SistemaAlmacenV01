using ALMACEN_V01.Services;
using Microsoft.AspNetCore.Mvc;

namespace ALMACEN_V01.Controllers
{
    public class SalidaController : Controller
    {
        private readonly ServiceSalida _serviceSalida;

        public SalidaController(ServiceSalida serviceSalida)
        {
            _serviceSalida = serviceSalida;
        }



        public IActionResult Index()
        {
            return View();
        }



        public IActionResult Create()
        {
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Json(await _serviceSalida.Get());
        }


        [HttpGet("GetSalida/{id}")]

        public async Task<IActionResult> GetSalida(int id)
        {
            return Json(await _serviceSalida.GetSalidaDetalle(id));
        }

        [HttpGet("Salida/GetEntrada/{id}")]

        public async Task<IActionResult> GetEntrada(int id)
        {
            return Json(await _serviceSalida.GetEntradaSelect(id));
        }











        [HttpGet]
        public async Task<IActionResult> DropDownReceptor()
        {
            return Json(await _serviceSalida.DropReceptor());
        }
        [HttpGet]
        public async Task<IActionResult> DropDownCentro()
        {
            return Json(await _serviceSalida.DropCentro());
        }
        [HttpGet]
        public async Task<IActionResult> DropDownUbicacion()
        {
            return Json(await _serviceSalida.DropUbicacion());
        }

        [HttpGet]
        public async Task<IActionResult> DropDownMaquina()
        {
            return Json(await _serviceSalida.DropMaquina());
        }
    }
}
