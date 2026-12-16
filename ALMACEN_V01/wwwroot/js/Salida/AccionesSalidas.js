

//VARIBALES DE LOS DATOS GENERALES DE LAS SALIDAS
const txtSalidaId = document.getElementById("txtidSalida");
const txtFecha = document.getElementById("txtFecha");
const txtReceptor = document.getElementById("txtReceptor");
const txtDescripcion = document.getElementById("txtDescripcion");

//VARIABLES MODAL BUSCAR ENTRADAS
const modalProducto = document.getElementById("txtProducto");
const modalIdProducto = document.getElementById("txtProductoId");






// BTN ACCEDEMOS AL MODAL PARA AGREGAR NUEVO DETALLE
const btnAgregarProducto = document.getElementById("btnNuevoDetalle");

//ACCEDEMOS AL BOTON PARA BUSCAR LA ENTRADA DE LOS PRODUCTOS
const btnBuscarEntradas = document.getElementById("btnBuscarEntradas");

//TABLA BUSCAR DETALLES
//DATATABLE
const tableEntradas = document.querySelector("#tablaEntradasModal");

//TABLA DETALLE SALIDA
const tbodyTableDetalles = document.getElementById("tbodyDetalles");
const tablaDetalles = document.getElementById("tablaDetalles");


//BTN GUARDAR SALIDA
const btnGuardar = document.getElementById("btnGuardar");

let DetalleSalida = [];
let DetallesEliminados = [];


//Guardamos los Drops para alimentar los selects de el modal Agregar Producto
let DropMaquina = [];
let DropCentro = [];


const parametros = new URLSearchParams(window.location.search);
const idSalida = parametros.get("id");

//EVENTOS
document.addEventListener("DOMContentLoaded",async () => {




    try {
        const response = await fetch(" https://localhost:7242/Salida/DropDownMaquina");

        if (!response.ok) {
            throw new Error("Error al obtener el drop maquinas");
        }
        const data = await response.json();
        DropMaquina = data;
        console.log(DropMaquina);
        
    } catch(error)
    {
        console.error(error);
    }


    try {
        const response = await fetch(" https://localhost:7242/Salida/DropDownCentro");

        if (!response.ok) {
            throw new Error("Error al obtener el drop maquinas");
        }
        const data = await response.json();
        DropCentro = data;
        console.log(DropMaquina);

    } catch (error) {
        console.error(error);
    }

    await LoadDropDown(
        "https://localhost:7242/Salida/DropDownReceptor",
        "txtReceptor",
        "Ocurrió un error al mostrar los receptores"
    )

    if (idSalida) {
        const datos = await ObtenerSalida(idSalida);
        console.log(datos);
        if (datos) {
            DetalleSalida = datos.detalles;
            CargarDatos(datos);
            MostrarDetalle(DetalleSalida);
        }
    }

});


//GUARDAR SALIDA
btnGuardar.addEventListener("click", () => {
    const form = document.querySelector('.FormSalida');

    if (!form.checkValidity()) {

        form.classList.add('was-validated');

        return;
    }
    Save();
});






//Abrimos modal agregar producto

let salida;
btnAgregarProducto.addEventListener("click", () => {
    MostrarModal("modalAgregarProducto");
});

//DELEGACION PARA LA TABLA BUSCAR ENTRADAS
tableEntradas.addEventListener("click", (e) => {
    const boton = e.target.closest(".btnAgregarSalida");
    console.log("click");
    if (boton) {
        const fila = boton.closest("tr");
        salida = tabla.row(fila).data();
        AgregarDetalle(salida);
        console.log(salida);

       
        
    }

});

//DELEGACION PARA IR GUARDANDO CANTIDAD, MAQUINA, CENTRO DE LA TABLA VISUALIZACION SALIDAS

//Para el input cantidad
tbodyTableDetalles.addEventListener("input", (e) => {
    if (!e.target.classList.contains("txtCantidad")) {
        return;
    }
    const fila = e.target.closest("tr");
    const indice = parseInt(fila.dataset.indice);

    DetalleSalida[indice].cantidad = parseFloat(e.target.value) || 0;
    console.log("input")
});

//Para el select Maquina y Centro
tbodyTableDetalles.addEventListener("change", (e) => {
    const fila = e.target.closest("tr");

    if (!fila) {
        return;
    }
    const indice = parseInt(fila.dataset.indice);
    if (e.target.classList.contains("selectMaquina")) {
        DetalleSalida[indice].maquinaId = parseInt(e.target.value) || 0;
    }

    if (e.target.classList.contains("selectCentro")) {
        DetalleSalida[indice].centroId = parseInt(e.target.value) || 0;
    }

});



//Delegacion para el boton eliminar
tbodyTableDetalles.addEventListener("click", (e) => {

    const btnEliminar = e.target.closest(".btnEliminar");

    if (!btnEliminar) {
        return;
    }

    const fila = e.target.closest("tr");

    if (!fila) {
        return;
    }
    const indice = parseInt(fila.dataset.indice);
    console.log("indeice", indice);
    //const indiceBuscado = DetalleSalida.findIndex(d => d.id == idEliminar);



    if (idSalida) {
        DetallesEliminados.push(DetalleSalida[indice].id);
        console.log("id", DetalleSalida[indice].id);
    }

   
  

   


    //Borramos ese elemento del arreglo

    DetalleSalida.splice(indice, 1);

    MostrarDetalle(DetalleSalida);


    console.log("Salida", DetalleSalida);

    console.log("Eliminados", DetallesEliminados);

});





function AgregarDetalle(salida) {

    const detalle = {
        
        producto: salida.producto,
        productoId: salida.productoId,
        entradaId: salida.id,

        detalleEntradaId:salida.detalleEntradaId,

        precioUnitario: salida.precioUnitario,
        ubicacion: salida.ubicacion,
        ubicacionId: salida.ubicacionId,
        cantidad: 0,
        maquinaId: 0,
        centroId:0,



    }
 
    DetalleSalida.push(detalle);
    console.log("ver",DetalleSalida)

    MostrarDetalle(DetalleSalida);

    /*  if (DetalleEntrada.length > 0) {
  
          mensajeTabla.textContent = "";
      }
      */
}
function MostrarDetalle(DetalleSalida) {

    tbodyTableDetalles.innerHTML = "";
    DetalleSalida.forEach((salida,indice) => {
        let nuevaFila = tbodyTableDetalles.insertRow();
        nuevaFila.dataset.indice = indice;

        let celdaProducto = nuevaFila.insertCell(0);
        celdaProducto.textContent = salida.producto;

        let celdaEntrada = nuevaFila.insertCell(1);
        celdaEntrada.textContent = salida.entradaId;

        let celdaPrecioU = nuevaFila.insertCell(2);
        celdaPrecioU.textContent = salida.precioUnitario;


        let celdaUbicacion = nuevaFila.insertCell(3);
        celdaUbicacion.textContent = salida.ubicacion;

        let celdaCantidad = nuevaFila.insertCell(4);
       // txtCantidad.textContent = salida.cantidad;
        const txtCantidad = document.createElement("input");
        txtCantidad.type = "number";
        txtCantidad.classList.add("form-control", "form-control-sm", "txtCantidad");
       // txtCantidad.dataset.indice = indice;
        txtCantidad.value = salida.cantidad || "";
        txtCantidad.required = true;
        celdaCantidad.appendChild(txtCantidad);
        const div = document.createElement("div");
        div.classList.add("invalid-feedback");
        celdaCantidad.appendChild(div);

        //form - select

        let celdaMaquina = nuevaFila.insertCell(5);
        //  celdaMaquina.textContent = salida.maquina;
        const selectMaquina = document.createElement("select");
        selectMaquina.dataset.indice = indice;
        selectMaquina.classList.add("selectMaquina", "form-select");
        selectMaquina.required = true;
        celdaMaquina.appendChild(selectMaquina);
        const divM = document.createElement("div");
        divM.classList.add("invalid-feedback");
        celdaMaquina.appendChild(divM);

        const opctionM = document.createElement("option");
        opctionM.selected = true;
        opctionM.disabled = true;
        
        opctionM.value = "";
        opctionM.textContent = "Elige una opción";
      
        selectMaquina.appendChild(opctionM);

        DropMaquina.forEach(maquina => {

            const opcion = document.createElement("option");
            opcion.value = maquina.value;
            opcion.textContent = maquina.text;

            selectMaquina.appendChild(opcion);

            selectMaquina.value = salida.maquinaId||"";
        });

    



        let celdaCentro = nuevaFila.insertCell(6);
        //celdaCentro.textContent = salida.centro;
        const selectCentro = document.createElement("select");
        //selectCentro.dataset.indice = indice;
        selectCentro.classList.add("selectCentro","form-select");
        selectCentro.required = true;
        celdaCentro.appendChild(selectCentro);
        const divC = document.createElement("div");
        divC.classList.add("invalid-feedback");
        celdaCentro.appendChild(divC);
        
        const opctionC = document.createElement("option");
        opctionC.selected = true;
        opctionC.disabled = true;
        opctionC.value = "";
        opctionC.textContent = "Elige una opción";
        selectCentro.appendChild(opctionC);


        DropCentro.forEach(centro => {

            const option = document.createElement("option");

            option.value = centro.value;
            option.textContent = centro.text;

            selectCentro.appendChild(option);
            selectCentro.value = salida.centroId||"";

        });
  
      
      

        let celdaAcciones = nuevaFila.insertCell(7);

        const btnEliminar = document.createElement("button");
        btnEliminar.textContent = "Eliminar";
        btnEliminar.type = "button";
        btnEliminar.classList.add("btnEliminar","btn-danger");
        celdaAcciones.appendChild(btnEliminar);
    })

}


//DATATABLE DONDE SE MOSTRARAN LAS ENTRADAS DE LOS PRODUCTOS AL BUSCAR

let tabla;
btnBuscarEntradas?.addEventListener("click", async () => {
    console.log("clock");

    if (modalProducto.value == "") {
        return;
    }


    const entradas = await ObtenerProductoEntrada(parseInt(modalIdProducto.value))
    console.log(entradas);

    if (tabla) {
        tabla.clear();
        tabla.rows.add(entradas);
        tabla.draw();
        return;
    }

    tabla = new DataTable("#tablaEntradasModal", {
        data: entradas,

        language: {
            url: "https://cdn.datatables.net/plug-ins/2.3.2/i18n/es-MX.json",
            info: "Mostrando _START_ a _END_ de _TOTAL_ entradas",
        },
        pageLength: 10,

        columns: [
            {
                data: "id",
                orderable: false,
                searchable: false,
},
            { data: "producto" },
            {
                data: "fecha",

                render: function (data, type) {

                    if (!data) return "";

                    const fecha = data.split("T")[0];
                    const [anio, mes, dia] = fecha.split("-");

                    // Para mostrar la fecha
                    if (type === "display") {
                        return `${dia}/${mes}/${anio}`;
                    }

                    // Para ordenar y buscar se conserva el valor original
                    return fecha;
                }


            },
            { data: "proveedor" },
            { data: "ubicacion" },
            { data: "precioUnitario" },
            { data: "disponible" },
           
            {
                data: "id",
                render: function (data) {
                    return `
                        <button
                         type="button"
                            class="btn btn-danger btn-sm btnAgregarSalida"
                            data-id="${data}">
                            Agregar salida
                        </button>
                    `;
                }
            }
        ],
        columnDefs: [
            {
                targets: "_all",
                className: "text-start"
            },
            {
                targets: 7,
                className: "text-center"
            }
        ],

        order: [[1, "desc"]],

        autoWidth: false,

        pageLength: 10,

        lengthMenu: [10, 25, 50, 100]
    });

});









//ACCIONES CRUD

    //OBTENER ENTRADA PARA ELEGIR EL PRODUCTO QUE SALDRA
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


//SAVE//


function Save() {


    let salida =
    {
        id: parseInt(txtSalidaId.value) || 0,
        fecha: txtFecha.value,
        receptorId: parseInt(txtReceptor.value),
        descripcion: txtDescripcion.value,

        DetalleSalida: DetalleSalida,
        IdEliminados: DetallesEliminados,
    }
    //Colocamos el mismo metodo ya que el filtrado lo hacemos en el backend, si es 
   //UPDATE Y CREATE
        Create(salida);
    
    
   
}


async function Create(detalle) {
    try {

        const respuesta = await fetch("https://localhost:7242/Salida/Save", {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(detalle)
        });

        // Convertimos la respuesta a JSON
        const resultado = await respuesta.json();

        // Si hubo un error
        if (!respuesta.ok) {
            throw new Error(resultado.mensaje || "Error al guardar la salida");
        }

        // Si todo salió correctamente
        Swal.fire({
            icon: 'success',
            title: '¡Guardado!',
            text: resultado.mensaje
        });

    } catch (error) {

        Swal.fire({
            icon: 'error',
            title: 'No se pudo guardar',
            text: error.message
        });

    }
}



//UPDATE OBTENER SALIDA
async function ObtenerSalida(id) {
    try {
        const respuesta = await fetch(`https://localhost:7242/GetSalida/${id}`)

        if (!respuesta.ok) {
            throw new Error("Ocurrio un error");

        }

        const data = await respuesta.json();
      //  console.log(data);
        return data;
    } catch(error)
    {
        console.error(error);
    }
}

//Cargar los datos de salida en los inputs para editar
function CargarDatos(datos) {

    txtSalidaId.value = datos.id;
    txtFecha.value = datos.fecha.substring(0, 10);
    txtReceptor.value = datos.receptorId;
    txtDescripcion.value = datos.descripcion;
}

//UPDATE
//async function Update(salida) {
//    try {
//        const respuesta = await fetch("https://localhost:7242/Salida/Save",
//            {
//                method: 'POST',
//                headers:
//                {
//                        'Content-Type':'application/json'
//                },
//                     body: JSON.stringify(salida)
//            })
//        if (!respuesta.ok) {
//            const mensaje = await respuesta.text();
//            throw new Error(mensaje || "Error al guardar la salida");
//        }
//        Swal.fire({
//            icon: 'success',
//            title: 'Guardado',
//            text: 'Cambios realizados correctamente'
//        });
           
//    } catch (error) {
//        Swal.fire({
//            icon: 'error',
//            title: 'Error',
//            text: error.message
//        });

//    }
//}