//VARIABLES

const btnAgregar = document.getElementById("btnAgregar");
const btnGuardar = document.getElementById("btnGuardar");

//INPUTS MODAL
const txtId = document.getElementById("txtid");
const txtNombre = document.getElementById("txtNombre");
const txtArea = document.getElementById("txtArea");
const CheckActivo = document.getElementById("chkActivo");

//DATATABLE
const table = document.querySelector("#table");

//VALIDAR MODAL
const modalGeneralRecep = document.getElementById("formGeneralReceptor");
//CAMBIAR TITULO MODAL
const tituloModal = document.getElementById("tituloModal");


//DELEGACION DE EVENTOS
let receptor;
table.addEventListener("click", (e) => {
    LimpiarInputs();
    const btnEditar = e.target.closest(".btnEditar");

    if (btnEditar) {
        const fila = btnEditar.closest("tr");
        receptor = tabla.row(fila).data();

        ValidarUpdate(modalGeneralRecep, tituloModal, "Editar Receptor");
        CargarInputs(receptor);
        MostrarModal("modalDetalleReceptor");
    }
});





//EVENTOS

btnAgregar.addEventListener("click", () => {
    LimpiarInputs();

    ValidarCreate(modalGeneralRecep, tituloModal, "Crear Receptor");
    MostrarModal("modalDetalleReceptor");
});

btnGuardar.addEventListener("click", () => {
    Save();
});




//CRUD

function Save() {
    let Receptor =
    {
        id: parseInt(txtId.value) || 0,
        nombre: txtNombre.value,
        area: txtArea.value,
        activo: CheckActivo.checked,

    }


    if (Receptor.id == 0) {
        Create(Receptor);
    } else {
        Update(Receptor);
    }
}

async function Create(receptor)
{
    const form = document.querySelector('.ModalCrear');

    if (!form.checkValidity()) {

        form.classList.add('was-validated');

        return;
    }
    try {
        const respuesta = await fetch("https://localhost:7242/Receptor/Save",
            {
                method: 'POST',
                headers:
                {
                    'Content-Type': 'application/json'
                },

                body: JSON.stringify(receptor)
            })
        if (!respuesta.ok) {
            const mensaje = await respuesta.text();
            throw new Error(mensaje || "Error al crear el receptor");
        }

        console.log(respuesta);
        Swal.fire({
            icon: 'success',
            title: 'Guardado',
            text: 'El receptor se guardó correctamente'
        });
    } catch(error)
    {
        Swal.fire({
            icon: 'error',
            title: 'Error',
            text: error.message
        });

    }
}

//UPDATE
async function Update(receptor) {
    const form = document.querySelector('.ModalEditar');
    if (!form.checkValidity()) {

        form.classList.add('was-validated');

        return;
    }
    try {
        const respuesta = await fetch("https://localhost:7242/Receptor/Update",
            {
                method: 'POST',
                headers:
                {
                    'Content-Type': 'application/json'
                },

                body: JSON.stringify(receptor)
            })
        if (!respuesta.ok) {
            const mensaje = await respuesta.text();
            throw new Error(mensaje || "Error al modificar el receptor");
        }

        console.log(respuesta);
        Swal.fire({
            icon: 'success',
            title: 'Guardado',
            text: 'El receptor se modificó correctamente'
        });
    } catch (error) {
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
function CargarInputs(receptor) {
    txtId.value = receptor.id;
    txtNombre.value = receptor.nombre;
    txtArea.value = receptor.area;
    CheckActivo.checked = receptor.activo;
}
function LimpiarInputs() {
    txtId.value = "";
    txtNombre.value = "";
    txtArea.value = "";
    CheckActivo.checked = "";
}