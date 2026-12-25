//VARIABLES
const btnAgregar = document.getElementById("btnAgregar");
const btnGuardar = document.getElementById("btnGuardar");

//VARIABLES DEL MODAL
const txtId = document.getElementById("txtid");
const txtNombre = document.getElementById("txtNombre");
const txtDescripcion = document.getElementById("txtDescripcion");
const CheckActivo = document.getElementById("chkActivo");

//DATATABLE
const table = document.querySelector("#table");

//VALIDAR MODAL
const modalGeneralInventario = document.getElementById("formGeneralInventario");
//CAMBIAR TITULO MODAL
const tituloModal = document.getElementById("tituloModal");


//EVENTOS
btnAgregar.addEventListener("click", () => {
    LimpiarInputs();
    ValidarCreate(modalGeneralInventario, tituloModal, "Crear Inventario");
    MostrarModal("modalDetalleTipoInventario");
});

btnGuardar.addEventListener("click", () => {
    Save();
});


//DELEGACION DE EVENTOS
let tipoinventario;
table.addEventListener("click", (e) => {
    LimpiarInputs();
    const btnEditar = e.target.closest(".btnEditar");

    if (btnEditar) {
        const fila = btnEditar.closest("tr");
        tipoinventario = tabla.row(fila).data();
        ValidarUpdate(modalGeneralInventario, tituloModal, "Editar Inventario");
        CargarInputs(tipoinventario);
        MostrarModal("modalDetalleTipoInventario");
    }


});






//CRUD

function Save() {
    let TipoInventario =
    {
        id: parseInt(txtId.value) || 0,
        nombre: txtNombre.value,
        descripcion: txtDescripcion.value,
        activo: CheckActivo.checked,

    }
    
    if (TipoInventario.id == 0) {
        Create(TipoInventario);
    } else {
        Update(TipoInventario);
    }
}


//CREATE

async function Create(TipoInventariol) {
    const form = document.querySelector('.ModalCrear');

    if (!form.checkValidity()) {

        form.classList.add('was-validated');

        return;
    }
    try {

        const respuesta = await fetch("https://localhost:7242/TipoInventario/Save",
            {
                method: 'POST',
                headers:
                {
                        'Content-Type': 'application/json'
                },
                    body: JSON.stringify(TipoInventariol)


            })

        if (!respuesta.ok) {
            const mensaje = await respuesta.text();
            throw new Error(mensaje || "Error al crear el Tipo de inventario");
        }
       
        Swal.fire({
            icon: 'success',
            title: 'Guardado',
            text: 'El Tipo de inventario se guardó correctamente'
        });


        GetTipoInventario();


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
async function Update(TipoInventariol) {
    const form = document.querySelector('.ModalEditar');
    if (!form.checkValidity()) {

        form.classList.add('was-validated');

        return;
    }

    try {

        const respuesta = await fetch("https://localhost:7242/TipoInventario/Update",
            {
                method: 'POST',
                headers:
                {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(TipoInventariol)


            })

        if (!respuesta.ok) {
            const mensaje = await respuesta.text();
            throw new Error(mensaje || "Error al modificar el Tipo de inventario");
        }
      
        Swal.fire({
            icon: 'success',
            title: 'Guardado',
            text: 'El Tipo de inventario se modificó correctamente'
        });



        GetTipoInventario();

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

function CargarInputs(tipoinventario) {
   
    txtId.value = tipoinventario.id;
    txtNombre.value = tipoinventario.nombre;
    txtDescripcion.value = tipoinventario.descripcion;
    CheckActivo.checked = tipoinventario.activo;

} 

function LimpiarInputs() {

    txtId.value = "";
    txtNombre.value ="";
    txtDescripcion.value = "";
    CheckActivo.checked = "";

} 