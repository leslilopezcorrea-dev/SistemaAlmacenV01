using ALMACEN_V01.Models.Dto.Request;
using ALMACEN_V01.Services;
using Microsoft.AspNetCore.Mvc;

namespace ALMACEN_V01.Controllers
{
    public class UsuarioController : Controller
    {


        private readonly ServiceUsuario _serviceUsuario;

        public UsuarioController(ServiceUsuario serviceUsuario)
        {
            _serviceUsuario = serviceUsuario;
        }




        public IActionResult Index()
        {
            return View();
        }


        [HttpGet]
        public IActionResult Get() 
        {
            var usuario=_serviceUsuario.Get();
            return Json(usuario);
        
        }

        [HttpPost]
        public IActionResult Save([FromBody]UsuarioRequest usuarioRequest)
        {
             _serviceUsuario.Save(usuarioRequest);
            return Ok();

        }

        [HttpGet]
        public IActionResult GetDropRoles()
        {
            return Json(_serviceUsuario.GetDrownRol());
        }


        [HttpPost]
        public IActionResult UpdateUsuario(int Id, [FromBody]  UsuarioRequest usuarioRequest)
        {
            _serviceUsuario.Update(Id, usuarioRequest);
            return Ok();
        }


        [HttpPost]
        public IActionResult UpdatePassword([FromBody]NuevaContraseñaRequest nuevaContraseñaRequest)
        {
           
                _serviceUsuario.UpdatePassword(nuevaContraseñaRequest);
                return Ok();
            
               
        }





    }
}
