using ALMACEN_V01.Models.Dto.Request.CentroC;
using ALMACEN_V01.Services;
using Microsoft.AspNetCore.Mvc;

namespace ALMACEN_V01.Controllers
{
    public class CentroCController : Controller
    {
        private readonly ServiceCentroC _serviceCentroC;

        public CentroCController(ServiceCentroC serviceCentroC)
        {
            _serviceCentroC = serviceCentroC;
        }

        public IActionResult Index()
        {
            return View();
        }

        //GET 
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Json(await _serviceCentroC.Get());   
        }

        //UPDATE
        [HttpPost]
        public async Task<IActionResult> Update([FromBody] CentroCRequest centroCRequest)
        {

            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            //si todo salio bien llamamos al metodo si no, ejecutamos el mensaje
            if(!await _serviceCentroC.Update(centroCRequest))
            {
                return BadRequest("Ocurrio un error al editar el centro");
            }
            return Ok();    
            
        }

        //CREATE
        [HttpPost]
        public async Task<IActionResult> Save([FromBody] CentroCRequest centroCRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await _serviceCentroC.Save(centroCRequest);
                return Ok();
        }
    }
}
