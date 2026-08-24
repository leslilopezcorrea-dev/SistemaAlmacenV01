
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



//DELEGACION DE EVENTOS
let categoria;

table.addEventListener("click", (e) => {
    console.log("entramossss");
    const btnEditar = e.target.closest(".btnEditar");

    if (btnEditar) {
        const fila = btnEditar.closest("tr");

        categoria = tabla.row(fila).data();
        console.log("cate", categoria);
        MostrarModal("modalDetalleCat");
        CargarInputs(categoria);

    }




});











//EVENTOS

BtnAgregar?.addEventListener("click", () => {
    MostrarModal("modalDetalleCat");
});

BtnGuardar?.addEventListener("click", () => {
    SaveCategoria();
    console.log("Entramos");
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

        console.log(respuesta); 
        Swal.fire({
            icon: 'success',
            title: 'Guardado',
            text: 'La categoria se guardó correctamente'
        });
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

  /*  const form = document.querySelector('.ModalEditar');
    if (!form.checkValidity()) {

        form.classList.add('was-validated');

        return;
    }
    */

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
    console.log(categoria);
    txtId.value = categoria.id;
    txtNombre.value = categoria.nombre;
    txtDescripcion.value = categoria.descripcion,
    CheckActivo.checked=categoria.activa

};