using ALMACEN_V01.Models;
using ALMACEN_V01.Models.Dto.Request.Salida;
using ALMACEN_V01.Services;
using Microsoft.AspNetCore.Mvc;

namespace ALMACEN_V01.Controllers
{
    public class SalidaController : Controller
    {
        private readonly ServiceSalida _serviceSalida;

        public SalidaController(ServiceSalida serviceSalida)
        {
            _serviceSalida = serviceSalida;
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
        public async Task<IActionResult> Get(DateTime? fechaInicial,DateTime? fechaFinal,int? receptorId)
        
            {
            return Json(await _serviceSalida.GetSalida(fechaInicial,fechaFinal,receptorId));
        }

        //Obtenemos la salida completa y sus detalles para Editar
        [HttpGet("GetSalida/{id}")]

        public async Task<IActionResult> GetSalida(int id)
        {
            return Json(await _serviceSalida.GetSalidaDetalle(id));
        }


        //Obtenemos los detalles entradas dek producto seleccionado
        [HttpGet("Salida/GetEntrada/{id}")]

        public async Task<IActionResult> GetEntrada(int id)
        {
            return Json(await _serviceSalida.GetEntradaSelect(id));
        }



        [HttpPost]
        public async Task<IActionResult> Save([FromBody] SalidaRequest salidaRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new OperacionResponse
                {
                    Exito = false,
                    Mensaje = "Los datos enviados no son válidos."
                });
            }

            OperacionResponse resultado;

            // Nueva salida
            if (salidaRequest.Id == 0)
            {
                resultado = await _serviceSalida.SaveSalida(salidaRequest);
            }
            // Editar salida
            else
            {
                resultado = await _serviceSalida.Update(salidaRequest);
            }

            // Si la operación principal falló, devolvemos el mensaje
            if (!resultado.Exito)
            {
                return BadRequest(resultado);
            }

            // Eliminar detalles seleccionados
            if (salidaRequest.IdEliminados != null &&
                salidaRequest.IdEliminados.Count > 0)
            {
                bool eliminado = await _serviceSalida.DeleteDetalle(salidaRequest);

                if (!eliminado)
                {
                    return BadRequest(new OperacionResponse
                    {
                        Exito = false,
                        Mensaje = "Ocurrió un error al eliminar el detalle de salida."
                    });
                }
            }

            return Ok(resultado);
        }




        //Eliminamos la Salida Completa

        [HttpPost]
        public async Task<IActionResult>DeleteSalida(int id)
        {
            if(!await _serviceSalida.DeleteSalida(id))
            {
                return BadRequest("Error al encontrar la salida a eliminar");
            }

            return Ok();
        }







        //DROPS

        [HttpGet]
        public async Task<IActionResult> DropDownReceptor()
        {
            return Json(await _serviceSalida.DropReceptor());
        }
        [HttpGet]
        public async Task<IActionResult> DropDownCentro()
        {
            return Json(await _serviceSalida.DropCentro());
        }


      /*  [HttpGet]
        public async Task<IActionResult> DropDownUbicacion()
        {
            return Json(await _serviceSalida.DropUbicacion());
        }
      */


        [HttpGet]
        public async Task<IActionResult> DropDownMaquina()
        {
            return Json(await _serviceSalida.DropMaquina());
        }
    }
}
