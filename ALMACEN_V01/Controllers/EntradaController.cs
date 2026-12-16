using ALMACEN_V01.Models.Dto.Request.Entrada;
using ALMACEN_V01.Services;
using Microsoft.AspNetCore.Mvc;

namespace ALMACEN_V01.Controllers
{
    public class EntradaController : Controller
    {

        private readonly ServiceEntrada _serviceEntrada;

        public EntradaController(ServiceEntrada serviceEntrada)
        {
            _serviceEntrada = serviceEntrada;

        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Create()
        {
            return View();
        }


        [HttpGet]
        public async Task<IActionResult>Get(DateTime? fechaInicial,DateTime? fechaFinal,int? proveedorId)
        {
            return Json(await _serviceEntrada.Get(fechaInicial,fechaFinal, proveedorId));   
        }





        //Obtenemos la entrada completa y sus detalles para Editar
        [HttpGet("GetEntrada/{id}")]

        public async Task<IActionResult> GetEntrada(int id)
        {
            return Json(await _serviceEntrada.GetEntradaDetalle(id));
        }


        
        //METODO SAVE
        [HttpPost]
        public async Task<IActionResult> Save([FromBody]EntradaRequest entradaRequest)
        {

            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);

            }

           
            //Si viene una entrada con Id 0 entonces es un nuevo registro
            if (entradaRequest.Id == 0)
            {
                await _serviceEntrada.SaveEntrada(entradaRequest);
                Console.WriteLine("CREATE");
                return Ok();
            }
            //Si la entrada trae un Id, entonces ya existe ese registro, se va a editar
            if(entradaRequest.Id!=0)
            {
                if (!await _serviceEntrada.Update(entradaRequest))
                {
                    return BadRequest("Ocurrió un error al buscar la entrada");
                }

                Console.WriteLine("UPDATE");
            }

            //Si la lista de IdEliminados no es null y trae algun Id Eliminamos
            if (entradaRequest.IdEliminados != null && entradaRequest.IdEliminados.Count>0)
            {

                if (!await _serviceEntrada.DeleteDetalle(entradaRequest))
                {
                    return BadRequest("Ocurrió un error al buscar la entrada");
                }
                Console.WriteLine("DELETE");
            }

            return Ok();
        }


        //Eliminamos la Entrada Completa
        [HttpPost]
        public async Task<IActionResult> DeleteEntrada(int id)
        {
            if (! await _serviceEntrada.DeleteE(id))
            {
                return BadRequest("Ocurrio un error al buscar la entrada a eliminar");
            }
            return Ok();
        }





     
        //DROPS

        [HttpGet]
        public async Task<IActionResult>GetDropProveedor()
        {


            return Json(await _serviceEntrada.DropProveedor());
        }


        [HttpGet]
        public async Task<IActionResult>GetDropUbicacion()
        {
            return Json(await _serviceEntrada.DropUbicacion());
        }

        [HttpGet]
        public async Task<IActionResult> GetDropProducto()
        {
            return Json(await _serviceEntrada.DropProducto());
        }



    }
}
