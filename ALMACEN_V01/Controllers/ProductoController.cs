using ALMACEN_V01.Models.Dto.Request.Producto;
using ALMACEN_V01.Services;
using Microsoft.AspNetCore.Mvc;

namespace ALMACEN_V01.Controllers
{
    public class ProductoController : Controller
    {
        private readonly ServiceProducto _serviceeProducto;


        public ProductoController (ServiceProducto _serviceProducto)
        {
            _serviceeProducto = _serviceProducto;   

        }

        public IActionResult Index()
        {
            return View();
        }

        //Get
        [HttpGet]
        public async Task<IActionResult>Get()
        {
            return Json(await _serviceeProducto.Get());
        }

        //Create
        [HttpPost]
        public async Task<IActionResult> Save([FromBody]ProductoRequest productoRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);

            }
            await _serviceeProducto.Save(productoRequest);
            return Ok();
        }

        //Update
        [HttpPost]
        public async Task<IActionResult>Update([FromBody]ProductoRequest productoRequest)
        {

            if (!ModelState.IsValid) 
            {
                return BadRequest(ModelState);
            
            }
            //si todo sale bien ejecutamos el metodo si no, ejecutamos el mensaje
            if (!await _serviceeProducto.Update(productoRequest))
            {
                return BadRequest("Error al buscar el producto a modificar");
            };
            
            
            return Ok();
        }


















        [HttpGet]
        public async Task<IActionResult>DropCategoria()
        {
            return Json(await _serviceeProducto.GetDropCategoria());
        }
        [HttpGet]
        public async Task<IActionResult>DropInventario()
        {
            return Json(await _serviceeProducto.GetDropInventario());   

        }
    }
}
