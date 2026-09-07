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




        // GET: CategoriaController
        public IActionResult Index()
        {
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Json( await _serviceCategoria.Get());   
        }



        [HttpPost]
        public async Task<IActionResult> Save([FromBody]CategoriaRequest categoria)
        {
            if (!ModelState.IsValid)
            {

                return BadRequest(ModelState);

            }
            await _serviceCategoria.Save(categoria);
            return Ok();
        }

        [HttpPost]

        public async Task<IActionResult> Update([FromBody] CategoriaRequest categoriaRequest)
        {
            if (!ModelState.IsValid)
            {

                return BadRequest(ModelState);

            }

            if (!await _serviceCategoria.Update(categoriaRequest)) 
            {

                return BadRequest("Ocurrio un error al buscar la categoria");
            }
            return  Ok();
        }
    }
}