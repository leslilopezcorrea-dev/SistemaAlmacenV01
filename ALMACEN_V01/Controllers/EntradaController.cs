using ALMACEN_V01.Models.Dto.Request.Entrada;
using ALMACEN_V01.Services;
using Microsoft.AspNetCore.Mvc;

namespace ALMACEN_V01.Controllers
{
    public class EntradaController : Controller
    {

        private readonly ServiceEntrada _serviceEntrada;

        public EntradaController(ServiceEntrada serviceEntrada)
        {
            _serviceEntrada = serviceEntrada;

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
        public async Task<IActionResult>Get()
        {
            return Json(await _serviceEntrada.Get());   
        }


        [HttpGet("GetEntrada/{id}")]

        public async Task<IActionResult> GetEntrada(int id)
        {
            return Json(await _serviceEntrada.GetEntradaDetalle(id));
        }


        [HttpPost]
        public async Task<IActionResult> Save([FromBody]EntradaRequest entradaRequest)
        {
           await _serviceEntrada.SaveEntrada(entradaRequest);
            return Ok();
        }





    }
}
