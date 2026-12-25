using ALMACEN_V01.Models.Dto.Request.Categoria;
using ALMACEN_V01.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ALMACEN_V01.Controllers
{
    public class CategoriaController : Controller
    {
        private readonly ServiceCategoria _serviceCategoria;


        public CategoriaController(ServiceCategoria serviceCategoria)
        {
            _serviceCategoria = serviceCategoria;
        }




        public IActionResult Index()
        {
            return View();
        }

        //GET
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Json( await _serviceCategoria.Get());   
        }

        //SAVE
        [HttpPost]
        public async Task<IActionResult> Save([FromBody]CategoriaRequest categoria)
        {
            if (!ModelState.IsValid)
            {

                return BadRequest(ModelState);

            }
            //llamamos al metodo Save de la clase service 
            await _serviceCategoria.Save(categoria);
            return Ok();
        }


        //UPDATE
        [HttpPost]

        public async Task<IActionResult> Update([FromBody] CategoriaRequest categoriaRequest)
        {
            if (!ModelState.IsValid)
            {

                return BadRequest(ModelState);

            }

            //si nada sale mal ejecutamos el metodo UPDATE si sucede algo ejecutamos el mensaje 
            if (!await _serviceCategoria.Update(categoriaRequest)) 
            {

                return BadRequest("Ocurrio un error al buscar la categoria");
            }
            return  Ok();
        }
    }
}