//VARIABLES DEL FORMULARIO SALIDAS
const txIdSalida = document.getElementById("txtidSalida");
const txFecha = document.getElementById("txtFecha");
const txtReceptor = document.getElementById("txtReceptor");
const txtDescripcion = document.getElementById("txtDescripcion");

//VARIABLES DEL MODAL
const txtIdDetalleS = document.getElementById("txtidDetalleSalida");
const modalProductoId = document.getElementById("modalProductoId");
const modalProducto = document.getElementById("modalProducto");
const modalEntradaId = document.getElementById("modalEntradaId");
//const modalEntrada = document.getElementById("modalEntrada");
//const modalUbicacion = document.getElementById("modalUbicacion");
const modalProveedor = document.getElementById("modalProveedor");
const modalDisponible = document.getElementById("modalDisponible");
const modalPrecio = document.getElementById("modalPrecio");
const modalUbicacionId = document.getElementById("modalUbicacionId");
const modalUbicacion = document.getElementById("modalUbicacion");
const modalMaquina = document.getElementById("modalMaquina");
const modalCentro = document.getElementById("modalCentro");

//INPUT BUSCAR PRODUCTOS
//const txtIdProducto = document.getElementById("txtIdProducto");

//LE ASIGNAREMOS LA DELEGACION DE EVENTOS A LA TABLA(BODY)
const tbodyProductoEntradas =document.getElementById("tbodyProductoEntradas");

//DROP ENTRADA
const btnBuscarEntradas = document.getElementById("btnBuscarEntradas");

//GUARDAMOS DETALLES
const btnGuardarDetalle = document.getElementById("btnAgregarDetalleSalida");

//ACCEDEMOS A LA TABLA ENTRADAS
const tablaEntradas = document.getElementById("tbodyProductoEntradas");

//ACCEDEMOS A LA TABLA DE VISUALIZACION DETALLES
const tablaDetalles = document.getElementById("tbodyDetalles");

//DROP ENTRADA
const BtnEntrada = document.getElementById("btnEntrada");


let Entradas = [];
let DetalleSalida = [];
let DetalleEliminados = [];


const parametros = new URLSearchParams(window.location.search);
const idSalida = parametros.get("id");

document.addEventListener("DOMContentLoaded", async () => {

    await Promise.all([
        LoadDropDown(
            "https://localhost:7242/Salida/DropDownReceptor",
            "txtReceptor",
            "Ocurrió un error al mostrar los receptores"
        ),

        LoadDropDown(
            "https://localhost:7242/Salida/DropDownCentro",
            "modalCentro",
            "Ocurrió un error al mostrar los centros"
        ),
       
        LoadDropDown(
            "https://localhost:7242/Salida/DropDownMaquina",
            "modalMaquina",
            "Ocurrió un error al mostrar las maquinas"
        )
    ]);


});




//DELEGACION DE EVENTOS
tbodyProductoEntradas.addEventListener("click", (e) => {


    const boton = e.target.closest(".btnAgregarSalida");

    if (!boton) {
        return;
    }
    const id = parseInt(boton.dataset.id);

    const entrada = Entradas.find(e => e.id === id);

    CargarInputs(entrada);
    console.log("Entrada seleccionada:", entrada);

    MostrarModal("modalAgregarProducto");
});










//EVENTOS
btnGuardarDetalle?.addEventListener("click", () => {
    let detalle =
    {
        id: parseInt(modalEntradaId.value) || 0,
        productoId: parseInt(modalProductoId.value),
        producto: modalProducto.value,
        //entradaId: parseInt(modalEntradaId),
        //entrada: 
        cantidad: parseFloat(modalCantidad.value),
        precio: parseFloat(modalPrecio.value),
        //ubicacionId:parseInt(txtUbicacion.value),
        ubicacion: modalUbicacion.value,
        maquinaId: parseInt(modalMaquina.value),
        maquina: modalMaquina.options[modalMaquina.selectedIndex].text,
        centroId: parseInt(modalCentro.value),
        centro: modalCentro.options[modalCentro.selectedIndex].text,


    }

    
    console.log(DetalleSalida);
    AgregarDetalle(detalle);
});


//Esta funcion agrega la entrada seleccionada a la tabla de salidas
function AgregarDetalle(detalle) {
    DetalleSalida.push(detalle);

    MostrarDetalle(DetalleSalida);

  /*  if (DetalleEntrada.length > 0) {

        mensajeTabla.textContent = "";
    }
    */
}


function MostrarDetalle(salida) {

    tablaDetalles.innerHTML = "";
    salida.forEach(salida => {
        let nuevaFila = tablaDetalles.insertRow();

        let celdaProudcto = nuevaFila.insertCell(0);
        celdaProudcto.textContent = salida.producto;

        let celdaEntrada = nuevaFila.insertCell(1);
        celdaEntrada.textContent = salida.id;

        let celdaCantidad = nuevaFila.insertCell(2);
        celdaCantidad.textContent = salida.cantidad;

        let celdaPrecioU = nuevaFila.insertCell(3);
        celdaPrecioU.textContent = salida.precio;

        let celdaUbicacion = nuevaFila.insertCell(4);
        celdaUbicacion.textContent = salida.ubicacion;

        let celdaMaquina = nuevaFila.insertCell(5);
        celdaMaquina.textContent = salida.maquina;

        let celdaCentro = nuevaFila.insertCell(6);
        celdaCentro.textContent = salida.centro;

        //let celdaAcciones = nuevaFila.insertCell(7);
    })

}




let entradaSeleccionada = null;
let tabla;
btnBuscarEntradas?.addEventListener("click",async  () => {
    console.log("clock");

    if (txtProducto.value == "") {
        return;
    }

  
    const entradas = await ObtenerProductoEntrada(parseInt(txtIdProducto.value))
    console.log(entradas);

    if (tabla) {
        tabla.clear();
        tabla.rows.add(data);
        tabla.draw();
        return;
    }

     tabla = new DataTable("#tablaEntradas", {
        data: entradas,

        pageLength: 10,

        columns: [
            { data: "id" },
            { data: "producto" },
            { data: "fecha" },
            { data: "proveedor" },
            { data: "ubicacion" },
            { data: "precio" },
            { data: "disponible" },
            {
                data: "id",
                render: function (data) {
                    return `
                        <button
                            class="btn btn-danger btn-sm btnAgregarSalida"
                            data-id="${data}">
                            Agregar salida
                        </button>
                    `;
                }
            }
        ]
    });





   /* tablaEntradas.innerHTML = "";
    entradas.forEach(entradas => {
        let nuevaFila = tablaEntradas.insertRow();

        let celdaNombre = nuevaFila.insertCell(0);
        celdaNombre.textContent = entradas.id;

        let celdaProducto = nuevaFila.insertCell(1);
        celdaProducto.textContent = entradas.producto;

        let celdaFecha = nuevaFila.insertCell(2);
        celdaFecha.textContent = entradas.fecha;
        let celdaProveedor = nuevaFila.insertCell(3);
        celdaProveedor.textContent = entradas.proveedor;
        let celdaFactura = nuevaFila.insertCell(4);
        celdaFactura.textContent = entradas.factura
        let celdaPrecio = nuevaFila.insertCell(5);
        celdaPrecio.textContent = entradas.precio;
        let celdaDisponible= nuevaFila.insertCell(6);
        celdaDisponible.textContent = entradas.disponible;
        let celdaAcciones = nuevaFila.insertCell(7);
       // celdaAcciones.textContent = entradas.disponible;

        const btnAgregar = document.createElement("button");
        btnAgregar.type = "button";
        btnAgregar.textContent = "Agregar salida";
        btnAgregar.classList.add("btn", "btn-sm", "btn-danger" , "btnAgregarSalida");
        btnAgregar.dataset.id = entradas.id;
        celdaAcciones.appendChild(btnAgregar);


   /*  nuevaFila.addEventListener("click", () => {

         entradaSeleccionada = entradas;
         console.log(entradaSeleccionada);
         console.log("id", entradaSeleccionada.id);
         BtnEntrada.textContent = entradaSeleccionada.id;
        

        });

       

}); */





   // const dropdown = bootstrap.Dropdown.getOrCreateInstance(btnEntrada);
    //dropdown.show();
});















//OBTENER ENTRADA PARA ELEGIR SU SALIDA
async function ObtenerProductoEntrada(id) {
    try {
        const respuesta = await fetch(`https://localhost:7242/Salida/GetEntrada/${id}`);

        if (!respuesta.ok) {
            throw new Error("Error al obtener el detalle");

        }

        const data = await respuesta.json();
        Entradas = data;
        return data;



    } catch (error) {
        Swal.fire({
            icon: 'error',
            title: 'Error',
            text: error.message
        });
    }
}


//LLENAR INPUTS MODAL
function CargarInputs(entrada) {
    modalEntradaId.value = entrada.id;
    modalProducto.value = entrada.producto;
    modalProductoId.value = entrada.productoId;
    modalPrecio.value = entrada.precio;
    modalProveedor.value = entrada.proveedor;
    modalDisponible.value = entrada.disponible;
    modalUbicacion.value = entrada.ubicacion;
    modalUbicacionId.value = entrada.ubicacionId;
}
 