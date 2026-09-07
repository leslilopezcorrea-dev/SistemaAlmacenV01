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


        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Json(await _serviceCentroC.Get());   
        }

        [HttpPost]
        public async Task<IActionResult> Update([FromBody] CentroCRequest centroCRequest)
        {

            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }


            if(!await _serviceCentroC.Update(centroCRequest))
            {
                return BadRequest("Ocurrio un error al editar el centro");
            }
            return Ok();    
            
        }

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
