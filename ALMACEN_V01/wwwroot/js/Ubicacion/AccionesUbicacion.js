//VARIABLES
const btnAgregar = document.getElementById("btnAgregar");
const btnGuardar = document.getElementById("btnGuardar");

//VARIABLES DEL MODAL
const txtId = document.getElementById("txtid");
const txtEstante = document.getElementById("txtEstante");
const txtNivel = document.getElementById("txtNivel");
const txtDescripcion = document.getElementById("txtDescripcion");
const checkActivo = document.getElementById("chkActivo");

//DATATABLE
const table = document.querySelector("#table");

//VALIDAR MODAL
const modalGeneralUbi = document.getElementById("formGeneralUbicacion");
//CAMBIAR TITULO AL MODAL
const tituloModal = document.getElementById("tituloModal");


//EVENTOS
btnAgregar.addEventListener("click", () => {
    LimpiarInputs();
    ValidarCreate(modalGeneralUbi, tituloModal, "Crear Ubicación")
    MostrarModal("modalDetalleUbicacion");
});

//BOTON GUARDAR
btnGuardar.addEventListener("click", () => {
    Save();
});

//DELEGACION DE EVENTOS

let ubicacion;
table.addEventListener("click", (e) => {
    LimpiarInputs();
    const btnEditar = e.target.closest(".btnEditar");

    if (btnEditar) {
        const fila = btnEditar.closest("tr");
        ubicacion = tabla.row(fila).data();
        ValidarUpdate(modalGeneralUbi, tituloModal,"Editar Ubicación")
        CargarInputs(ubicacion);
        MostrarModal("modalDetalleUbicacion");

    }

});




//CRUD
function Save() {
    let Ubicacion=
    {
        id: parseInt(txtId.value) || 0,
        estante: txtEstante.value,
        nivel: txtNivel.value,
        descripcion: txtDescripcion.value,
        activa: checkActivo.checked,



    }

    if (Ubicacion.id == 0) {

        Create(Ubicacion);


    } else {
        Update(Ubicacion);
    }
}


//CREATE
async function Create(Ubicacion) {
    const form = document.querySelector('.ModalCrear');
    if (!form.checkValidity()) {

        form.classList.add('was-validated');

        return;
    }
    try {
        const respuesta = await fetch("https://localhost:7242/Ubicacion/Save",
            {
                method: 'POST',
                headers:
                {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(Ubicacion)
            })

        if (!respuesta.ok) {
            const mensaje = await respuesta.text();
            throw new Error(mensaje || "Error al crear la ubicación");
        }
        
        Swal.fire({
            icon: 'success',
            title: 'Guardado',
            text: 'La ubicación se guardó correctamente'
        });
        GetUbicacion();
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

async function Update(Ubicacion) {
    const form = document.querySelector('.ModalEditar');
    if (!form.checkValidity()) {

        form.classList.add('was-validated');

        return;
    }
    try {
        const respuesta = await fetch("https://localhost:7242/Ubicacion/Update",
            {
                method: 'POST',
                headers:
                {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(Ubicacion)
            })

        if (!respuesta.ok) {
            const mensaje = await respuesta.text();
            throw new Error(mensaje || "Error al modificar la ubicación");
        }
       
        Swal.fire({
            icon: 'success',
            title: 'Guardado',
            text: 'La ubicación se guardó correctamente'
        });
        GetUbicacion();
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

function CargarInputs(ubicacion) {

    txtId.value = ubicacion.id;
    txtEstante.value = ubicacion.estante;
    txtNivel.value = ubicacion.nivel;
    txtDescripcion.value = ubicacion.descripcion;
    checkActivo.checked = ubicacion.activa;

}

function LimpiarInputs() {

    txtId.value = "";
    txtEstante.value = "";
    txtNivel.value = "";
    txtDescripcion.value = "";
    checkActivo.checked = "";

}