
document.addEventListener("DOMContentLoaded", () => {
    LoadDropDown("https://localhost:7242/Producto/DropCategoria", "selectCategoria","Ocurrio un error al mostrar las categorias");
    LoadDropDown("https://localhost:7242/Producto/DropInventario", "selectTInventario","Ocurrio un error al mostrar el nombre de los inventarios");
});


//VARIABLES 
const btnAgregar = document.getElementById("btnAgregar");
const btnGuardar = document.getElementById("btnGuardar");

//VARIABLES MODAL
const txtId = document.getElementById("txtid");
const txtNombre = document.getElementById("txtNombre");
const txtCodigo = document.getElementById("txtCodigo");
const txtUnidadM = document.getElementById("txtUnidadMe");
const selectCategoria = document.getElementById("selectCategoria");
const selectInventario = document.getElementById("selectTInventario");
const checkActivo = document.getElementById("chkActivo");

//DATATABLE
const table = document.querySelector("#table");

//Validar modal
const modalGeneralProducto = document.getElementById("formGeneralProducto");

//Cambiar titulo al modal
const tituloModal = document.getElementById("tituloModal");



//EVENTOS
btnAgregar.addEventListener("click", () => {
    LimpiarInputs();
    ValidarCreate(modalGeneralProducto, tituloModal,"Crear Producto")
    MostrarModal("modalDetalleProducto");
});


btnGuardar.addEventListener("click", () => {
    Save();
});


//DELEGACION DE EVENTOS
let producto;
table.addEventListener("click", (e) => {
    LimpiarInputs();
    const btnEditar = e.target.closest(".btnEditar");
    if (btnEditar) {
        const fila = btnEditar.closest("tr");
        producto = tabla.row(fila).data();

        ValidarUpdate(modalGeneralProducto, tituloModal, "Editar Producto")
        MostrarModal("modalDetalleProducto");
        CargarInputs(producto);


    }
})












//CRUD
function Save() {
    let Producto=
    {
        id: parseInt(txtId.value) || 0,
        nombre: txtNombre.value,
        codigo: txtCodigo.value,
        unidadMedida: txtUnidadM.value,
        categoriaId: selectCategoria.value,
        tipoInventarioId: selectInventario.value,
        activo: checkActivo.checked,


    }
   
    if (Producto.id == 0) {
        Create(Producto);
    } else {
        Update(Producto);
    }
}


async function Create(Producto) {
    const form = document.querySelector('.ModalCrear');

    if (!form.checkValidity()) {

        form.classList.add('was-validated');

        return;
    }
    try {
        const respuesta = await fetch("https://localhost:7242/Producto/Save",
            {
                method: 'POST',
                headers:
                {
                        'Content-Type': 'application/json'
                },
                body: JSON.stringify(Producto)
            })
        if (!respuesta.ok) {
            const mensaje = await respuesta.text();
            throw new Error(mensaje || "Error al crear el producto"
            );

           
        };
        Swal.fire({
            icon: 'success',
            title: 'Guardado',
            text: 'El producto se guardó correctamente'
        });

        GetProducto()

    } catch(error) {
        Swal.fire({
            icon: 'error',
            title: 'Error',
            text: error.message
        });
    }
};

async function Update(Producto) {
    const form = document.querySelector('.ModalEditar');
    if (!form.checkValidity()) {

        form.classList.add('was-validated');

        return;
    }
    try {
        const respuesta = await fetch("https://localhost:7242/Producto/Update",
            {
                method: 'POST',
                headers:
                {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(Producto)
            })
        if (!respuesta.ok) {
            const mensaje = await respuesta.text();
            throw new Error(mensaje || "Error al modificar el producto"
            );

           
        };
        Swal.fire({
            icon: 'success',
            title: 'Guardado',
            text: 'El producto se modificó correctamente'
        });
        GetProducto()

    } catch (error) {
        Swal.fire({
            icon: 'error',
            title: 'Error',
            text: error.message
        });
    }
}



//UTILIDADES
function CargarInputs(producto) {
    txtId.value = producto.id;
    txtNombre.value = producto.nombre;
    txtCodigo.value = producto.codigo;
    txtUnidadM.value = producto.unidadMedida;
    selectCategoria.value = producto.categoriaId;
    selectInventario.value = producto.tipoInventarioId;
    checkActivo.checked = producto.activo;

}
function LimpiarInputs(producto) {
    txtId.value = "";
    txtNombre.value = "";
    txtCodigo.value = "";
    txtUnidadM.value = "";
    selectCategoria.value = "";
    selectInventario.value = "";
    checkActivo.checked = "";

}

