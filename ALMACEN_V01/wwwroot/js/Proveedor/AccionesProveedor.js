//Variables

const BtnGuardar = document.getElementById("btnGuardar");
const BtnAgregar = document.getElementById("btnAgregar");

//VARIABLES DEL MODAL AGREGAR
const txtId = document.getElementById("txtid");
const txtNombre = document.getElementById("txtNombre");
const txtTelefono = document.getElementById("txtTelefono");
const txtDireccion = document.getElementById("txtDireccion");
const CheckActivo = document.getElementById("chkActivo");


//Variable para acceder al la tabla del datatable
const table = document.querySelector("#table");

//Validar Modal
const modalGeneralProvee = document.getElementById("formGeneralProvee");
//Cambiar Texto al Modal
const TituloModal = document.getElementById("tituloModal");



//DELEGACION DE EVENTOS
let proveedor;

table.addEventListener("click", (e) => {
    LimpiarInputs();
    const btnEditar = e.target.closest(".btnEditar")


    if (btnEditar) {
        const fila = btnEditar.closest("tr");
        proveedor = tabla.row(fila).data();

        ValidarUpdate(modalGeneralProvee, TituloModal,"Editar Proveedor");
        MostrarModal("modalDetalleProvee");
        CargarInputs(proveedor);

    }
});





//EVENTOS
BtnAgregar?.addEventListener("click", () => {

    ValidarCreate(modalGeneralProvee, TituloModal, "Crear Proveedor");
    LimpiarInputs();
    MostrarModal("modalDetalleProvee");
});

//BOTON GUARDAR
BtnGuardar?.addEventListener("click", () => {
    Save();
});



function Save() {
    
    let Proveedor =
    {
        id:parseInt(txtId.value) || 0,
        nombre: txtNombre.value,
        telefono: txtTelefono.value,
        direccion: txtDireccion.value,
        activo: CheckActivo.checked

    }

    if (Proveedor.id == 0) {
        Create(Proveedor);
    }
    else {
        Update(Proveedor);
    }
}


//ACCIOBES CRUD
async function Create(proveedor) {

    const form = document.querySelector('.ModalCrear');

    if (!form.checkValidity()) {

        form.classList.add('was-validated');

        return;
    }
    try {
        const respuesta = await fetch("https://localhost:7242/Proveedor/Save",
            {
                method: 'POST',
                headers:
                {
                        'Content-Type': 'application/json'
                },
                    body:JSON.stringify(proveedor)
            })
        if (!respuesta.ok) {
            const mensaje = await respuesta.text();
            throw new Error(mensaje || "Error al crear el proveedor");
        }

      
        Swal.fire({
            icon: 'success',
            title: 'Guardado',
            text: 'El proveedor se guardó correctamente'
        });

        GetProveedor();
    }
    catch(error)
    {
        Swal.fire({
            icon: 'error',
            title: 'Error',
            text: error.message
        });
    }
}


//UPDATE

async function Update(proveedor) {
    const form = document.querySelector('.ModalEditar');
    if (!form.checkValidity()) {

        form.classList.add('was-validated');

        return;
    }
    try {
        const respuesta = await fetch("https://localhost:7242/Proveedor/Update",
            {
                method: 'POST',
                headers:
                {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(proveedor)
            })
        if (!respuesta.ok) {
            const mensaje = await respuesta.text();
            throw new Error(mensaje || "Error al actualizar el proveedor");
        }

       
        Swal.fire({
            icon: 'success',
            title: 'Guardado',
            text: 'Se guardaron los cambios correctamente'
        });

        GetProveedor();
    }
    catch (error) {
        Swal.fire({
            icon: 'error',
            title: 'Error',
            text: error.message
        });
    }
}











//MODAL

function MostrarModal(modalId) {
    const modal = new bootstrap.Modal(document.getElementById(modalId));
    modal.show();
}

function CargarInputs(proveedor) {
    txtId.value = proveedor.id;
    txtNombre.value = proveedor.nombre;
    txtTelefono.value = proveedor.telefono;
    txtDireccion.value = proveedor.direccion;
    CheckActivo.checked = proveedor.activo;

}

function LimpiarInputs() {
    txtId.value ="";
    txtNombre.value = "";
    txtTelefono.value = "";
    txtDireccion.value = "";
    CheckActivo.checked = "";
}