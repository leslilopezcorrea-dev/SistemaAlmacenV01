using ALMACEN_V01.Models.Dto.Request.Proveedor;
using ALMACEN_V01.Services;
using Microsoft.AspNetCore.Mvc;

namespace ALMACEN_V01.Controllers
{
    public class ProveedorController : Controller
    {
        private readonly ServiceProveedor _serviceProveedor;
        public ProveedorController(ServiceProveedor serviceProveedor)
        {
            _serviceProveedor = serviceProveedor;
        }





        public IActionResult Index()
        {
            return View();
        }


        [HttpGet]
        public async Task<IActionResult>Get()
        {
           return Json( await _serviceProveedor.Get());
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] ProveedorRequest proveedor)
        {

            if (!ModelState.IsValid)
            {

                return BadRequest(ModelState);

            }
            await _serviceProveedor.Save(proveedor);
            return Ok();
        }

        [HttpPost]

        public async Task<IActionResult> Update([FromBody]ProveedorRequest proveedorRequest)
        {

            if (!ModelState.IsValid)
            {

                return BadRequest(ModelState);

            }


            if (!await _serviceProveedor.Update(proveedorRequest))
            {
                return BadRequest("Ocurrio un error al buscar el proveedor");
            }
            return Ok();
        }

    }
}
