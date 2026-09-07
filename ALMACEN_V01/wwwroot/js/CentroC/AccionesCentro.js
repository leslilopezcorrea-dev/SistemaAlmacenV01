//Variables

const btnAgregar = document.getElementById("btnAgregar");
const btnGuardar = document.getElementById("btnGuardar");


//VARIABLES MODAL

const txtId = document.getElementById("txtid");
const txtNombre = document.getElementById("txtNombre");
const txtDescripcion = document.getElementById("txtDescripcion");
const CheckActivo = document.getElementById("chkActivo");

//Variable para acceder al la tabla del datatable
const table = document.querySelector("#table");

//Validar Modal
const modalGeneralCentro = document.getElementById("formGeneralCentro");

//Cambiar texto al Modal
const TituloModal = document.getElementById("tituloModal");


//EVENTOS
btnAgregar?.addEventListener("click", () => {
    LimpiarInputs();
    ValidarCreate(modalGeneralCentro, TituloModal, "Crear Centro")
    MostrarModal("modalDetalleCentroC");
});

btnGuardar?.addEventListener("click", () => {
    Save();
});

//DELEGACION DE EVENTOS

let centro;
table.addEventListener("click", (e) => {
    LimpiarInputs();
    const btnEditar = e.target.closest(".btnEditar");

    if (btnEditar) {
        const fila = btnEditar.closest("tr");
        centro = tabla.row(fila).data();

        ValidarUpdate(modalGeneralCentro, TituloModal, "Editar Centro")
        MostrarModal("modalDetalleCentroC");
        CargarInputs(centro);
        console.log("inputs",centro);
    }
});




function Save() {

    let Centro =
    {
        id:parseInt(txtId.value) || 0,
        nombre: txtNombre.value,
        descripcion: txtDescripcion.value,
        activo: CheckActivo.checked,

    }


    if (Centro.id == 0) {
        Create(Centro);
    }
    else {
        Update(Centro);
    }
}



//CRUD

//CREATE

async function Create(centro) {

    const form = document.querySelector('.ModalCrear');

    if (!form.checkValidity()) {

        form.classList.add('was-validated');

        return;
    }
    try {
        const respuesta = await fetch("https://localhost:7242/CentroC/Save",
            {
                method: 'POST',
                headers:
                {
                        'Content-Type': 'application/json'
                },
                body: JSON.stringify(centro)
            })

        if (!respuesta.ok) {
            const mensaje = await respuesta.text();
            throw new Error(mensaje || "Error al crear el centro de costo");
            }

        console.log(respuesta);
        Swal.fire({
            icon: 'success',
            title: 'Guardado',
            text: 'El centro se guardó correctamente'
        });


    } catch(error)
    {
        Swal.fire({
            icon: 'error',
            title: 'Error',
            text: error.message
        });
    }
};


//UPDATE
async function Update(centro) {
    const form = document.querySelector('.ModalEditar');
    if (!form.checkValidity()) {

        form.classList.add('was-validated');

        return;
    }
    try {
        const respuesta = await fetch("https://localhost:7242/CentroC/Update",
            {
                method: 'POST',
                headers:
                {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(centro)
            })

        if (!respuesta.ok) {
            const mensaje = await respuesta.text();
            throw new Error(mensaje || "Error al modificar");
        }

        console.log(respuesta);
        Swal.fire({
            icon: 'success',
            title: 'Guardado',
            text: 'El centro se modifico correctamente'
        });


    } catch (error) {
        Swal.fire({
            icon: 'error',
            title: 'Error',
            text: error.message
        });
    }
};
















//MODAL
function MostrarModal(modalId) {
    const modal = new bootstrap.Modal(document.getElementById(modalId));
    modal.show();
};

function CargarInputs(centro) {
    txtId.value = centro.id;
    txtNombre.value = centro.nombre;
    txtDescripcion.value = centro.descripcion;
    CheckActivo.checked = centro.activo;


}

function LimpiarInputs() {
    txtId.value = "";
    txtDescripcion.value = "";
    CheckActivo.checked = "";


}