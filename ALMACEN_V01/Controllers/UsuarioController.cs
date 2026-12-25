using ALMACEN_V01.Models.Dto.Request.Usuario;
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


        //Get
        [HttpGet]
        public async Task<IActionResult> Get() 
        {
            var usuario= await _serviceUsuario.Get();
            return Json(usuario);
        
        }

        //Create
        [HttpPost]
        public async Task<IActionResult>Save([FromBody]UsuarioRequest usuarioRequest)
        {

            if (!ModelState.IsValid) 
            {
            return BadRequest(ModelState);
            
            
            }
             var resultado= await  _serviceUsuario.Save(usuarioRequest);

            if(!resultado)
            {
                return BadRequest("El usuario ya exise");
            }
            return Ok();

        }



        //Update
        [HttpPost]
        public async Task< IActionResult> UpdateUsuario(int Id, [FromBody]  UsuarioRequest usuarioRequest)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

           


           var UsuarioUpdate= await _serviceUsuario.Update(Id, usuarioRequest);

            //si algo sale mal ejecutamos el mensaje
            if(!UsuarioUpdate)
            {
                return BadRequest("Ocurrio un error al buscar el usuario, verifique si existe");

            }
            return Ok();
        }



        //Update password
        [HttpPost]
        public async Task< IActionResult> UpdatePassword([FromBody]NuevaContraseñaRequest nuevaContraseñaRequest)
        {
           if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

           //si todo sale bien ejecutamos el metodo, si no ejecutamos el mensaje
            if(!await _serviceUsuario.UpdatePassword(nuevaContraseñaRequest))
            {
                return BadRequest("Las contraseñas no coinciden");
            }
            


            return Ok();
            
               
        }



        //Drops
        [HttpGet]
        public async Task<IActionResult> GetDropRoles()
        {
            return Json(await _serviceUsuario.GetDrownRol());
        }








    }
}
