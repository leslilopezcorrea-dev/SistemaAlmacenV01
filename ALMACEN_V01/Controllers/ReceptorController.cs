using ALMACEN_V01.Models.Dto.Request.Receptor;
using ALMACEN_V01.Services;
using Microsoft.AspNetCore.Mvc;

namespace ALMACEN_V01.Controllers
{
    public class ReceptorController : Controller
    {

        private readonly ServiceReceptor _serviceReceptor;

        public ReceptorController (ServiceReceptor serviceReceptor)
        {
            _serviceReceptor = serviceReceptor;
        }
        public IActionResult Index()
        {
            return View();
        }

        //Get
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Json(await _serviceReceptor.Get());
        }

        //Create
        [HttpPost]
        public async Task<IActionResult>Save([FromBody]ReceptorRequest receptor)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await _serviceReceptor.Save(receptor);
            return Ok();
        }

        //Update
        [HttpPost]
        public async Task<IActionResult> Update([FromBody] ReceptorRequest receptorRequest)
        {

            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await _serviceReceptor.Update(receptorRequest);
            return Ok();

        }
    }
}
