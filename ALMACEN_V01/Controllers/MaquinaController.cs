using ALMACEN_V01.Models.Dto.Request.Maquina;
using ALMACEN_V01.Services;
using Microsoft.AspNetCore.Mvc;

namespace ALMACEN_V01.Controllers
{
    public class MaquinaController : Controller
    {
        private readonly ServiceMaquina _serviceMaquina;
        public MaquinaController(ServiceMaquina serviceMaquina)
        {
            _serviceMaquina = serviceMaquina;

        }



        public IActionResult Index()
        {
            return View();
        }


        //Get 
        public async Task<IActionResult> Get()
        {
            return Json( await  _serviceMaquina.Get());    
        }

        //Create
        public async Task<IActionResult> Save([FromBody]MaquinaRequest maquinaRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await _serviceMaquina.Save(maquinaRequest);
           return Ok();
        }

        //Update
        public async Task<IActionResult> Update([FromBody] MaquinaRequest maquinaRequest)
        {

            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }


            // si todo sale bien llamamos al metodo si no ejecutamos el mensaje.
            if(!await _serviceMaquina.Update(maquinaRequest))
            {
                return BadRequest("Ocurrio un error al buscar la máquina");
            }
            
            return Ok();
        }
    }
}
