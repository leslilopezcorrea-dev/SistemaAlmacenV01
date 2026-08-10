
document.addEventListener("DOMContentLoaded", () => {

    LoadDropDown("https://localhost:7242/Usuario/GetDropRoles", "selectRol");
});





//VARIABLES

const BtnAgregar = document.getElementById("btnAgregar");
const BtnGuardar = document.getElementById("btnGuardar");
const BtnEditar = document.getElementById("btnEditar");
const BtnSavePassword = document.getElementById("btnGuardarPassword");
const table = document.querySelector("#table");

//Cambiar Texto al Modal
const TituloModalEditar = document.getElementById("tituloModal");

const TxtId = document.getElementById("txtid");
const TxtNombre = document.getElementById("txtNombre");
const SelectRol = document.getElementById("selectRol");
const CheckActivo = document.getElementById("chkActivo");

//Inputs para cambiar la contraseña
const Password1 = document.getElementById("txtPassword1");
const Password2 = document.getElementById("txtPassword2");



//EVENTOS//
//------//
BtnAgregar?.addEventListener("click", () => {
    TituloModalEditar.textContent = '';
    TituloModalEditar.textContent = 'Crear Usuario'
    MostrarModal("modalDetalle");

  
});



//SAVE / UPDATE
BtnGuardar?.addEventListener("click", () => {

    SaveUsuario();
});

//CHANGE PASSWORD

BtnSavePassword.addEventListener("click", () => {

    ChangePasword(Password1.value, Password2.value);
});






//DELEGACION DE EVENTOS//
//--------------------//

let usuario;
table.addEventListener("click", (e) => {

    const btnPassword = e.target.closest(".btnPassword");
    const btnEditar = e.target.closest(".btnEditar");
    if (btnEditar) {
        const fila = btnEditar.closest("tr");
        usuario = tabla.row(fila).data();

       
        TituloModalEditar.textContent = '';
        TituloModalEditar.textContent='Editar Usuario'
        MostrarModal("modalDetalle");
        CargarInputs(usuario);

        
    }

    if (btnPassword) {
        const fila = btnPassword.closest("tr");
        usuario = tabla.row(fila).data();
        MostrarModal("modalPassword");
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

function CreateUser(Usuario) {

    fetch("https://localhost:7242/Usuario/Save",
        {
            method:'POST',
            headers:
            {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(Usuario)
        })
        .then(response => {
            if (!response.ok) {
                throw new Error("Error al guardar el usuario");
               
            }

        })
        .catch(error => {
            console.error(error);
           
     });
};


//UPDATE
function UpdateUser(Id, Usuario) {

    console.log("Entramos al fetch")
    fetch(`https://localhost:7242/Usuario/UpdateUsuario/${Id}`,
        {
            method: "POST",
            headers:
            {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(Usuario)
        })
        .then(response => {
            if (!response.ok) {
                throw new Error("Error al editar el usuario");
            }
        })
        .catch(error => {
            console.error(error);
        });
};

//CHANGE PASSWORD
function ChangePasword(Password1, Password2) {
    
    let UsuarioPassword =
    {
        Id: usuario.id,
        Password1: Password1,
        Password2: Password2
    }
    console.log("contraseñas", UsuarioPassword);

    fetch(`https://localhost:7242/Usuario/UpdatePassword`,
        {
            method: "POST",
            headers:
            {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(UsuarioPassword)

        })
        .then(response => {
            if (!response.ok) {
                throw new Error("Error al cambiar la contraseña");
            }

        })
        .catch(error => {
            console.error(error);
        });


};











//MODAL
function MostrarModal(modalId) {
    const modal = new bootstrap.Modal(document.getElementById(modalId));

    modal.show();

    LimpiarInputs(usuario);
}


//UTILIDADES

function CargarInputs(usuario) {

    console.log(usuario);
    TxtId.value = usuario.id,
    TxtNombre.value = usuario.nombre,
    SelectRol.value=usuario.rol_Id,
    CheckActivo.checked=usuario.activo
};

function LimpiarInputs(usuario) {
    TxtId.value ="",
        TxtNombre.value ="",
        SelectRol.value = "",
        CheckActivo.checked = ""
};