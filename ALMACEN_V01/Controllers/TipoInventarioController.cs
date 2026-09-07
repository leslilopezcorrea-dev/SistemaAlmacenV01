using ALMACEN_V01.Models.Dto.Request.TipoInventario;
using ALMACEN_V01.Services;
using Microsoft.AspNetCore.Mvc;

namespace ALMACEN_V01.Controllers
{
    public class TipoInventarioController : Controller
    {
        private readonly ServiceTipoInventario _serviceTipoInventario;

        public TipoInventarioController(ServiceTipoInventario serviceTipoInventario)
        {
            _serviceTipoInventario = serviceTipoInventario;
        }



        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]

        public async Task<IActionResult> Get()
        {
            return Json( await _serviceTipoInventario.Get());
        }

        [HttpPost]
        public async Task<IActionResult>Save ([FromBody] TipoInventarioRequest tipoInventarioRequest)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await _serviceTipoInventario.Save(tipoInventarioRequest))
            {
                return BadRequest("Ya existe ese nombre");

            }
            
            return Ok();
        }


        [HttpPost]
        public async Task<IActionResult> Update([FromBody] TipoInventarioRequest tipoInventarioRequest)
        {

            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await _serviceTipoInventario.Update(tipoInventarioRequest))
            {
                return BadRequest("No pudimos encontrar el elemento a editar");

            }

            return Ok();
        }


    }
}
