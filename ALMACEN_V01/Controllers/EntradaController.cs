using ALMACEN_V01.Models;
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
                return BadRequest(new OperacionResponse
                {
                    Exito = false,
                    Mensaje = "Los datos enviados no son válidos."
                });

            }
            OperacionResponse resultado;


            //Si viene una entrada con Id 0 entonces es un nuevo registro
            if (entradaRequest.Id == 0)
            {
                resultado= await _serviceEntrada.SaveEntrada(entradaRequest);
                
            }
            //Si la entrada trae un Id, entonces ya existe ese registro, se va a editar
            else
            {
                resultado = await _serviceEntrada.Update(entradaRequest);
            }


            // Si la operación principal falló, devolvemos el mensaje
            if (!resultado.Exito)
            {
                return BadRequest(resultado);
            }

            //Si la lista de IdEliminados no es null y trae algun Id Eliminamos
            if (entradaRequest.IdEliminados != null && entradaRequest.IdEliminados.Count>0)
            {
                bool eliminado = await _serviceEntrada.DeleteDetalle(entradaRequest);



                    if (!eliminado)
                {
                    return BadRequest(new OperacionResponse
                    {
                        Exito = false,
                        Mensaje = "Ocurrió un error al eliminar el detalle de entrada."
                    });
                }


            }

            return Ok(resultado);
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
