
//Variables


const BtnAgregar = document.getElementById("btnAgregar");
const BtnGuardar = document.getElementById("btnGuardar");


//Variables del Modal Crear Categoria
const txtId = document.getElementById("txtid");
const txtNombre = document.getElementById("txtNombre");
const txtDescripcion = document.getElementById("textCategoria");
const CheckActivo = document.getElementById("chkActivo");

//Variable para acceder al la tabla del datatable
const table = document.querySelector("#table");

//Validar Modal
const modalCategoria = document.getElementById("formGeneralCate");
//Cambiar text al modal
const tituloModal = document.getElementById("tituloModal");

//DELEGACION DE EVENTOS
let categoria;

table.addEventListener("click", (e) => {
    limpiarInputs();
    const btnEditar = e.target.closest(".btnEditar");

    if (btnEditar) {
        const fila = btnEditar.closest("tr");

        categoria = tabla.row(fila).data();
        //Lo usamos para cambiar el texto del encabezado del modal, dependiendo de que botón se selecciono Crear o Editar
        modalCategoria.classList.remove('was-validated');
        modalCategoria.classList.remove('ModalCrear');
        tituloModal.textContent = '';
        tituloModal.textContent = 'Editar Categoria'
        modalCategoria.classList.add('ModalEditar');

        MostrarModal("modalDetalleCat");
        CargarInputs(categoria);

    }




});





//EVENTOS

BtnAgregar?.addEventListener("click", () => {
    limpiarInputs();
    modalCategoria.classList.remove('was-validated');
    modalCategoria.classList.remove('ModalEditar');
    tituloModal.textContent = '';
    tituloModal.textContent = 'Crear Categoria'
    modalCategoria.classList.add('ModalCrear');
    MostrarModal("modalDetalleCat");
});

BtnGuardar?.addEventListener("click", () => {
    SaveCategoria();
    
});




//ACCIONES CRUD

 function SaveCategoria() {
     let categoria =
     {
         id: parseInt(txtId.value) || 0,
         nombre: txtNombre.value,
         descripcion: txtDescripcion.value,
         activa: CheckActivo.checked,

     };

     if (categoria.id == 0) {
         CreateCategoria(categoria);
     }
     else {
         UpdateCategoria(categoria);
     }

}



//CREATE

async function CreateCategoria(categoria) {

    const form = document.querySelector('.ModalCrear');
    if (!form.checkValidity()) {

        form.classList.add('was-validated');

        return;
    }

    try {
        const respuesta = await fetch("https://localhost:7242/Categoria/Save",
            {
                method: 'POST',
                headers:
                {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(categoria)
            })

        if (!respuesta.ok) {
            const mensaje = await respuesta.text();
            throw new Error(mensaje || "Error al crear la categoria");

        }

 
        Swal.fire({
            icon: 'success',
            title: 'Guardado',
            text: 'La categoria se guardó correctamente'
        });

        GetCategoria();
    } catch (error) {
        Swal.fire({
            icon: 'error',
            title: 'Error',
            text: error.message
        });
    }
    
}


//UPDATE
async function UpdateCategoria(Categoria) {

    const form = document.querySelector('.ModalEditar');
    if (!form.checkValidity()) {

        form.classList.add('was-validated');

        return;
    }
    

    try {
        const response = await fetch(`https://localhost:7242/Categoria/Update`,
            {
                method: "POST",
                headers:
                {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(Categoria)
            }
        );

        if (!response.ok) {
            const mensaje = await response.text();
            throw new Error(mensaje || "Error al editar categoria");
        }


        Swal.fire({
            icon: 'success',
            title: 'Guardado',
            text: 'Se guardaron los cambios correctamente'
        });
      
        GetCategoria();
    } catch (error) {
        Swal.fire({
            icon: 'error',
            title: 'Error',
            text: error.message
        });
    }
}







//UTILIDADES
function MostrarModal(modalId) {
    const modal = new bootstrap.Modal(document.getElementById(modalId));

    modal.show();

   
}

function CargarInputs(categoria) {
    
    txtId.value = categoria.id;
    txtNombre.value = categoria.nombre;
    txtDescripcion.value = categoria.descripcion,
    CheckActivo.checked=categoria.activa

};
function limpiarInputs() {
   
    txtId.value = "";
    txtNombre.value = "";
    txtDescripcion.value = "";
    CheckActivo.checked = "";

};