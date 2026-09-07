using ALMACEN_V01.Models.Dto.Request.Ubicacion;
using ALMACEN_V01.Models.Dto.Response.Ubicacion;
using ALMACEN_V01.Services;
using Microsoft.AspNetCore.Mvc;

namespace ALMACEN_V01.Controllers
{
    public class UbicacionController : Controller
    {

        private readonly ServiceUbicacion _serviceUbicacion;

        public UbicacionController(ServiceUbicacion serviceUbicacion)
        {
            _serviceUbicacion = serviceUbicacion;

        }
        public IActionResult Index()
        {
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Json( await _serviceUbicacion.Get());    
        }

        [HttpPost]

        public async Task<IActionResult> Save([FromBody] UbicacionRequest ubicacionRequest)
        {
            if (!ModelState.IsValid)
            {

                return BadRequest(ModelState);
            }
            await _serviceUbicacion.Save(ubicacionRequest);
            return Ok();
        }


        [HttpPost]

        public async Task<IActionResult> Update([FromBody] UbicacionRequest ubicacionRequest)
        {

            if (!ModelState.IsValid) 
            {

                return BadRequest(ModelState);
            }


            if(!await _serviceUbicacion.Update(ubicacionRequest))
            {
                return BadRequest("Error al buscar la ubicacion a modificar");
            }
            
            return Ok();
        }


    }
}
