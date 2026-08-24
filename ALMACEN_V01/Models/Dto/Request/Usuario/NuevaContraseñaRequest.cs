using System.ComponentModel.DataAnnotations;

namespace ALMACEN_V01.Models.Dto.Request.Usuario
{
    public class NuevaContraseñaRequest
    {
        public int Id { get; set; }


        [Required(ErrorMessage = "La nueva contraseña es obligatoria.")]
        [RegularExpression(
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z\d]).{8,}$",
            ErrorMessage = "La contraseña debe tener mínimo 8 caracteres, una mayúscula, una minúscula, un número y un carácter especial."
        )]
        public string Password1 {get; set;}

        [Required(ErrorMessage = "Debes confirmar la contraseña.")]
        public string Password2 {get; set;}
    }
}
