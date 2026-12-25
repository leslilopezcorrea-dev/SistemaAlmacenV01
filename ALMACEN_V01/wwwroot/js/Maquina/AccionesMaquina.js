//Variables
const btnAgregar = document.getElementById("btnAgregar");
const btnGuardar = document.getElementById("btnGuardar");

//VARIABLES DEL MODAL

const txtId = document.getElementById("txtid");
const txtModelo = document.getElementById("txtModelo");
const txtNoEconomico = document.getElementById("txtNoEconomico");
const txtSerie = document.getElementById("txtSerie");
const checkActivo = document.getElementById("chkActivo");

//ACCEDEMOS AL DATATABLE
const table = document.querySelector("#table")

//VALIDAMOS MODAL
const modalGeneralMaquina = document.getElementById("formGeneralMaquina");

//CAMBIAR TITULO AL MODAL
const tituloModal = document.getElementById("tituloModal");

//EVENTOS
btnAgregar?.addEventListener("click", () => {
    LimpiarInputs();
    ValidarCreate(modalGeneralMaquina, tituloModal, "Crear Máquina");
    MostrarModal("modalDetalleMaquina");
});

//BOTON GUARDAR
btnGuardar?.addEventListener("click", () => {

    Save();
});


//DELEGACION DE EVENTOS
let maquina;
table.addEventListener("click", (e) => {
    LimpiarInputs();
    const btnEditar = e.target.closest(".btnEditar");
    if (btnEditar) {
        const fila = btnEditar.closest("tr");
        maquina = tabla.row(fila).data();

        ValidarUpdate(modalGeneralMaquina, tituloModal, "Editar Máquina");
        MostrarModal("modalDetalleMaquina");
        CargarInpust(maquina);
    }
});



function Save() {
    let Maquina =
    {
        id: parseInt(txtId.value) || 0,
        modelo: txtModelo.value,
        noeconomico: txtNoEconomico.value,
        serie:txtSerie.value,
        activa: checkActivo.checked,
    }

    if (Maquina.id == 0) {
        Create(Maquina);
    }
    else {
        Update(Maquina);
    }

}


//METODO CREATE
async function Create(maquina) {
    const form = document.querySelector('.ModalCrear');

    if (!form.checkValidity()) {

        form.classList.add('was-validated');

        return;
    }
    try {

        const respuesta = await fetch("https://localhost:7242/Maquina/Save",
            {
                method: 'POST',
                headers:
                {
                        'Content-Type': 'application/json'
                },
                    body: JSON.stringify(maquina)
            })
        if (!respuesta.ok) {
            const mensaje = await respuesta.text();
            throw new Error(mensaje || "Error al dar de alta la máquina");
        }
       
        Swal.fire({
            icon: 'success',
            title: 'Guardado',
            text: 'La máquina se guardó correctamente'
        });

        GetMaquina();

    } catch (error){
        Swal.fire({
            icon: 'error',
            title: 'Error',
            text: error.message
        });
    }
}

//METODO UPDATE

async function Update(maquina) {

    const form = document.querySelector('.ModalEditar');
    if (!form.checkValidity()) {

        form.classList.add('was-validated');

        return;
    }

    try {

        const respuesta = await fetch("https://localhost:7242/Maquina/Update",
            {
                method: 'POST',
                headers:
                {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(maquina)
            })
        if (!respuesta.ok) {
            const mensaje = await respuesta.text();
            throw new Error(mensaje || "Error al modificar");
        }
      
        Swal.fire({
            icon: 'success',
            title: 'Guardado',
            text: 'Se modifico exitosamente'
        });

        GetMaquina();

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

    const Modal = new bootstrap.Modal(document.getElementById(modalId));
    Modal.show();

}
//UTILIDADES
function CargarInpust(maquina) {
    txtId.value = maquina.id;
    txtNoEconomico.value = maquina.noEconomico;
    txtModelo.value = maquina.modelo;
    txtSerie.value = maquina.serie;
    checkActivo.checked = maquina.activa;

}
function LimpiarInputs() {
    txtId.value = "";
    txtNoEconomico.value = "";
    txtModelo.value = "";
    txtSerie.value = "";
    checkActivo.checked = "";
}