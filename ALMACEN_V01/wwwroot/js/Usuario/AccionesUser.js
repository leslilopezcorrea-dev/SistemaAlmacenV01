
document.addEventListener("DOMContentLoaded", () => {

    LoadDropDown("https://localhost:7242/Usuario/GetDropRoles", "selectRol","Ocurrio un error al mostrar los roles");
});





//VARIABLES

const BtnAgregar = document.getElementById("btnAgregar");
const BtnGuardar = document.getElementById("btnGuardar");
const BtnEditar = document.getElementById("btnEditar");
const BtnSavePassword = document.getElementById("btnGuardarPassword");
const table = document.querySelector("#table");

//Cambiar Texto al Modal
const TituloModal = document.getElementById("tituloModal");

const TxtId = document.getElementById("txtid");
const TxtNombre = document.getElementById("txtNombre");
const SelectRol = document.getElementById("selectRol");
const CheckActivo = document.getElementById("chkActivo");

//Inputs para cambiar la contraseña
const Password1 = document.getElementById("txtPassword1");
const Password2 = document.getElementById("txtPassword2");


//Validar Modales
const ModalGeneral = document.getElementById("formGeneral");


//EVENTOS//
//------//
BtnAgregar?.addEventListener("click", () => {
    ModalGeneral.classList.remove('was-validated');
    ModalGeneral.classList.remove('ModalEditar');
    TituloModal.textContent = '';
    TituloModal.textContent = 'Crear Usuario'
    ModalGeneral.classList.add('ModalCrear'); 
    MostrarModal("modalDetalle");
    LimpiarInputs();

  
});



//SAVE / UPDATE
BtnGuardar?.addEventListener("click", () => {

    SaveUsuario();
});

//CHANGE PASSWORD

BtnSavePassword.addEventListener("click", () => {
   
    if (PasswordValidada) {
        ChangePasword(Password1.value, Password2.value);
    }
    LimpiarInputsPassword();
});



//VALIDAR CONTRASEÑA

//const password = document.getElementById("txtPassword1");
//const password2 = document.getElementById("txtPassword2");
let PasswordValidada = false;

Password1.addEventListener("input", ValidarContraseña);
Password2.addEventListener("input", ValidarContraseña);


function ValidarContraseña() {
    const valor = Password1.value.trim();
    const valor2 = Password2.value.trim();

    // Si ambos campos están vacíos, limpiar las validaciones
    if (valor === "" && valor2 === "") {
        ["longitud", "mayuscula", "minuscula", "numero", "especial", "coinciden"]
            .forEach(id => actualizarRegla(id, null));

        PasswordValidada = false;
        return;
    }

    const longitud = valor.length >= 8;
    const mayuscula = /[A-Z]/.test(valor);
    const minuscula = /[a-z]/.test(valor);
    const numero = /\d/.test(valor);
    const especial = /[^A-Za-z\d]/.test(valor);

    actualizarRegla("longitud", valor === "" ? null : longitud);
    actualizarRegla("mayuscula", valor === "" ? null : mayuscula);
    actualizarRegla("minuscula", valor === "" ? null : minuscula);
    actualizarRegla("numero", valor === "" ? null : numero);
    actualizarRegla("especial", valor === "" ? null : especial);

    const coinciden = valor === valor2 && valor !== "" && valor2 !== "";

    actualizarRegla(
        "coinciden",
        valor2 === "" ? null : coinciden
    );

    PasswordValidada =
        longitud &&
        mayuscula &&
        minuscula &&
        numero &&
        especial &&
        coinciden;
}


function actualizarRegla(id, cumple) {
    const elemento = document.getElementById(id);
    const icon = elemento.querySelector(".span_icon");

    elemento.classList.remove("Valido", "Invalido");
    icon.classList.remove("Valido", "Invalido");

    // Estado neutral
    if (cumple === null) {
        icon.textContent = "";
        return;
    }

    elemento.classList.add(cumple ? "Valido" : "Invalido");
    icon.classList.add(cumple ? "Valido" : "Invalido");

    icon.textContent = cumple ? "✓" : "×";

    return cumple;
}

function MostrarPassword(id, boton) {
    const input = document.getElementById(id);
    const icono = boton.querySelector("i");
    if (input.type === "password") {
        input.type = "text";
        icono.classList.remove("bi-eye");
        icono.classList.add("bi-eye-slash");

    }
    else {
        input.type = "password";
        icono.classList.remove("bi-eye-slash");
        icono.classList.add("bi-eye");

    }
}





//DELEGACION DE EVENTOS//
//--------------------//

let usuario;
table.addEventListener("click", (e) => {

    const btnPassword = e.target.closest(".btnPassword");
    const btnEditar = e.target.closest(".btnEditar");
    if (btnEditar) {
        const fila = btnEditar.closest("tr");
       
        usuario = tabla.row(fila).data();



        ModalGeneral.classList.remove('was-validated');
        ModalGeneral.classList.remove('ModalCrear');
        TituloModal.textContent = '';
        TituloModal.textContent = 'Editar Usuario'
        //ModalGeneral.id = ''
        ModalGeneral.classList.add('ModalEditar');
        MostrarModal("modalDetalle");
        CargarInputs(usuario);
      

        
    }

    if (btnPassword) {
        const fila = btnPassword.closest("tr");
        usuario = tabla.row(fila).data();
        MostrarModal("modalPassword");
        LimpiarInputsPassword();
        ValidarContraseña();
    }
});



//ACCIONES CRUD//
//------------//

//SAVE
function SaveUsuario() {

    let Usuario =
    {
        Id: parseInt(TxtId.value) || 0,
        Nombre: TxtNombre.value,
        Rol_id: parseInt(SelectRol.value),
        Activo: CheckActivo.checked,

    };
    console.log("id",Usuario.Id)


   

    if (Usuario.Id == 0) {

        CreateUser(Usuario);
    }
    else {
        UpdateUser(Usuario.Id, Usuario);
    }

};

//CREATE
async function CreateUser(Usuario) {



    const form = document.querySelector('.ModalCrear');

    if (!form.checkValidity()) {

        form.classList.add('was-validated');

        return;
    }
    try {
        const response = await fetch("https://localhost:7242/Usuario/Save",
            {
                method: 'POST',
                headers:
                {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(Usuario)
            })

        if (!response.ok) {

            const mensaje = await response.text();
            throw new Error(mensaje || "Error al crear el usuario"
            );

        }
        Swal.fire({
            icon: 'success',
            title: 'Guardado',
            text: 'El Usuario se guardó correctamente'
        });
        GetUsers();

    } catch(error) {
            Swal.fire({
                icon: 'error',
                title: 'Error',
                text: error.message
            });
           
     }
};


//UPDATE
async function UpdateUser(Id, Usuario) {

    const form = document.querySelector('.ModalEditar');
    if (!form.checkValidity()) {

        form.classList.add('was-validated');

        return;
    }


    try { 
    const response = await fetch(`https://localhost:7242/Usuario/UpdateUsuario/${Id}`,
        {
            method: "POST",
            headers:
            {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(Usuario)
        }
    );
       
            if (!response.ok) {
                const mensaje = await response.text();
                throw new Error(mensaje|| "Error al editar usuario");
            }

           
            Swal.fire({
                icon: 'success',
                title: 'Guardado',
                text: 'Se guardaron los cambios correctamente'
            });
        GetUsers();
        
       }catch(error) {
            Swal.fire({
                icon: 'error',
                title: 'Error',
                text: error.message
            });
        }
}

//CHANGE PASSWORD
async function ChangePasword(Password1, Password2) {

    const form = document.querySelector('.needs-validation-password');
    if (!form.checkValidity()) {

        form.classList.add('was-validated');

        return;
    }
   
    let UsuarioPassword =
    {
        Id: usuario.id,
        Password1: Password1,
        Password2: Password2
    }
   
    try {
        const response = await fetch(`https://localhost:7242/Usuario/UpdatePassword`,
            {
                method: "POST",
                headers:
                {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(UsuarioPassword)

            }
        );
         
            if (!response.ok) {
                const mensaje = await response.text();
                throw new Error(mensaje|| "Error al cambiar la contraseña");
                
        }
        Swal.fire({
            icon: "success",
            title: "¡Guardado!",
            text: "Contraseña cambiada exitosamente"
        });
           
        }catch(error) {

        Swal.fire({
            icon: "error",
            title: "Error",
            text: error.message
        });
      }


};





//MODAL
function MostrarModal(modalId) {
    const modal = new bootstrap.Modal(document.getElementById(modalId));

    modal.show();

    
}


//UTILIDADES

function CargarInputs(usuario) {

    console.log(usuario);
    TxtId.value = usuario.id,
    TxtNombre.value = usuario.nombre,
    SelectRol.value=usuario.rol_Id,
    CheckActivo.checked=usuario.activo
};

function LimpiarInputs() {
    TxtId.value = "";
    TxtNombre.value = "";
    SelectRol.value = "";
    CheckActivo.checked = "";
};

function LimpiarInputsPassword() {
    Password1.value = "";
    Password2.value = "";
};