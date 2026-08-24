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


//DELEGACION DE EVENTOS

let proveedor;

table.addEventListener("click", (e) => {
    LimpiarInputs();
    const btnEditar = e.target.closest(".btnEditar")


    if (btnEditar) {
        const fila = btnEditar.closest("tr");
        proveedor = tabla.row(fila).data();
        MostrarModal("modalDetalleProvee");
        CargarInputs(proveedor);

    }
});





//EVENTOS
BtnAgregar?.addEventListener("click", () => {
    LimpiarInputs();
    MostrarModal("modalDetalleProvee");
});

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

        console.log(respuesta);
        Swal.fire({
            icon: 'success',
            title: 'Guardado',
            text: 'El proveedor se guardó correctamente'
        });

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

        console.log(respuesta);
        Swal.fire({
            icon: 'success',
            title: 'Guardado',
            text: 'Se guardaron los cambios correctamente'
        });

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