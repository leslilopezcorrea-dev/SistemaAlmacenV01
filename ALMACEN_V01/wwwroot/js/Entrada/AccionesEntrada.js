


//VARIABLES DEL FORMULARIO ENTRADA
const txtIdEntrada = document.getElementById("txtidEntrada");
const txtFecha = document.getElementById("txtFecha");
const txtProveedor = document.getElementById("txtProveedor");
const txtNoFactura = document.getElementById("txtNoFactura");
const txtNotas = document.getElementById("txtNotas");



//VARIABLES DEL FORMULARIO DETALLE
const txtId = document.getElementById("txtidDetalleEntrada");
const txtProducto = document.getElementById("txtProducto");
const txtCantidad = document.getElementById("txtCantidad");
const txtPrecioU = document.getElementById("txtPrecioU");
const txtUbicacion = document.getElementById("txtUbicacion");



//CAMBIAMOS MENSAJE DE LA TABLA
const mensajeTabla = document.getElementById("mensajeSinDetalles");
//ACCEDEMOS A LA TABLA DETALLES
const tablaDetalle = document.getElementById("tbodyDetalles");
//GUARDAMOS DETALLES
const btnGuardarDetalle = document.getElementById("btnAgregarDetalle");
//GUARDAMOS EL FORMULARIO
const btnSave = document.getElementById("btnGuardar");

//ACCEDEMOS AL DATATABLE
//const table= document.querySelector("#table");


//BOTON EDITAR
//const btnEditar = document.getElementById("btnEditar");


//LOGICA PARA LA TABLA DETALLES
//ARREGLO DETALLE ENTRADA
let DetalleEntrada = [];
let DetalleEliminados = [];

const parametros = new URLSearchParams(window.location.search);
const idEntrada = parametros.get("id");



//VENTOS
document.addEventListener("DOMContentLoaded", async () => {
   LoadDropDown("https://localhost:7242/Entrada/GetDropUbicacion", "txtUbicacion", "Ocurrio un error al mostrar la ubicación");
   LoadDropDown("https://localhost:7242/Entrada/GetDropProveedor", "txtProveedor", "Ocurrio un error al mostrar los proveedores");

    if (idEntrada) {
        const datos = await ObtenerEntrada(idEntrada);
        console.log("res", datos);
        if (datos) {
            CargarDatos(datos);

            DetalleEntrada = datos.detalles;
            MostrarDetalle(DetalleEntrada);
        }
    }
});






btnGuardarDetalle?.addEventListener("click", () => {

    let detalle =
    {

        productoId: idseleccionado,
        producto: txtProducto.value,
        cantidad: parseFloat(txtCantidad.value),
        precioUnitario: parseFloat(txtPrecioU.value),
        ubicacionId: parseInt(txtUbicacion.value),
        ubicacion: txtUbicacion.options[txtUbicacion.selectedIndex].text,

    }
    console.log("DETALLE", detalle);
   /* if (idEntrada) {
        
    } else {
        detalle =
        {
            productoId: parseInt(txtProducto.value),
            cantidad: parseFloat(txtCantidad.value),
            precioUnitario: parseFloat(txtPrecioU.value),
            ubicacionId: parseInt(txtUbicacion.value),
            ubicacion:txtUbicacion.options[txtUbicacion.selectedIndex].text,


        }
    }*/

    AgregarDetalle(detalle);
});

btnSave.addEventListener("click", () => {

    Save();
});


//DELEGACION DE EVENTOS
/*
table?.addEventListener("click", (e) => {
    console.log("delegacion");
    const btnEditar = e.target.closest(".btnEditar");
    if (btnEditar) {
        const id = e.target.dataset.id;
        console.log("id", id)
        // Update(id);
        CreartablaEditar(id);
       
       
      //  console.log("respuesta", Update(id));
    }


});

*/




function AgregarDetalle(detalle) {
    
    DetalleEntrada.push(detalle);
    MostrarDetalle(DetalleEntrada);

    if (DetalleEntrada.length > 0) {

        mensajeTabla.textContent = "";
    }
   
}


function MostrarDetalle(Detalles) {

    tablaDetalle.innerHTML = "";

    console.log(Detalles);
    Detalles.forEach((detalle, indice) => {
        let nuevaFila = tablaDetalle.insertRow();

        let celdaNombre = nuevaFila.insertCell(0);
        celdaNombre.textContent = detalle.producto;

        let celdaCantidad = nuevaFila.insertCell(1);
        celdaCantidad.textContent = detalle.cantidad;


        let celdaPrecio = nuevaFila.insertCell(2);
        celdaPrecio.textContent = detalle.precioUnitario;

        let celdaUbicacion = nuevaFila.insertCell(3);
        celdaUbicacion.textContent = detalle.ubicacion;

       
        let celdaAcciones = nuevaFila.insertCell(4);
        

        if (Detalles.length == 0) {

            mensajeTabla.textContent = "No hay productos agregadados a esta entrada";
        }
        else {
            mensajeTabla.textContent = "";
        }

       /* boton.type = "button";
        boton.classList.add("btn", "btn-sm", "btn-danger");
        boton.textContent = "Eliminar";
       
        boton?.addEventListener("click", () => {
            DetalleEntrada.splice(indice, 1);

            MostrarDetalle(DetalleEntrada);

            if (Detalles.length == 0) {

                mensajeTabla.textContent = "No hay productos agregadados a esta entrada";
            }
        });




        celdaAcciones.appendChild(boton);
        */
        BtnDetalles(Detalles, celdaAcciones,indice);
        
    })


}

//GUARDAR FORMULARIO
function Save() {
    let entrada =
    {
        id: parseInt(txtIdEntrada.value) || 0,
        fecha: txtFecha.value,
        proveedorId: parseInt(txtProveedor.value),
        noFactura: txtNoFactura.value,
        notas: txtNotas.value,

        detalleEntradas: DetalleEntrada,
        idEliminados: DetalleEliminados,

    }
    console.log(entrada);



       Create(entrada);
    
   
   
}




//CREATE
async function Create(entrada) {
    try {

        const respuesta = await fetch("https://localhost:7242/Entrada/Save",
            {
                method: 'POST',
                headers:
                {
                        'Content-Type':'application/json'
                },

                body: JSON.stringify(entrada)

            })

        if (!respuesta.ok) {
            const mensaje = await respuesta.text();
            throw new Error(mensaje|| "Error al crear la entrada")
        }

        Swal.fire({
            icon: 'success',
            title: 'Guardado',
            text: 'El centro se guardó correctamente'
        });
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

async function ObtenerEntrada(id) {
    try {
        const respuesta = await fetch(`https://localhost:7242/GetEntrada/${id}`);
           
                if (!respuesta.ok) {
                    throw new Error("Error al obtener el detalle");
                    
        }
                
                const data=await respuesta.json();  
             
                 return data;
       
                

    } catch(error)
    {
        Swal.fire({
            icon: 'error',
            title: 'Error',
            text: error.message
        });
    }
}


//CARGAR DATOS AL EDITAR

function CargarDatos(datos) {
    txtidEntrada.value = datos.id;
    txtFecha.value = datos.fecha.substring(0,10);
    txtProveedor.value = datos.proveedorId;
    txtNoFactura.value = datos.noFactura;
    txtNotas.value = datos.notas;

};

//Creamos esta funcion para crear los botones dinamicamente de la tabla donde cargamos los detalles
function BtnDetalles(Detalles, celdaAcciones,indice) {

    //Obtenemos el indice de caja fila
    const detalle = Detalles[indice];

    //si no hay un id de entrada creamos el boton Eliminar ya que estaremos CREANDO un objeto
    if (!idEntrada ) {

        //Creamos el boton
        const botonEliminar = document.createElement("button");
        
        botonEliminar.type = "button";
        botonEliminar.classList.add("btn", "btn-sm", "btn-danger");
        botonEliminar.textContent = "Eliminar";

        //Creamos el evento del boton eliminar
        botonEliminar.addEventListener("click", () => {
            Detalles.splice(detalle, 1);

            //Volvemos a pintar la tabla
            MostrarDetalle(DetalleEntrada);


            
            if (Detalles.length == 0) {

                mensajeTabla.textContent = "No hay productos agregadados a esta entrada";
            }
        });

        //Agregamos el boton al html
        celdaAcciones.appendChild(botonEliminar);
    }

        //UPDATE una entrada

    else {

      //Creamos el boton Editar
        const botonEditar = document.createElement("button");

        botonEditar.type = "button";
        botonEditar.classList.add("btn", "btn-sm", "btn-primary");
        botonEditar.textContent = "Editar";


        //Le asignamos el su evento al boton Editar
        botonEditar.addEventListener("click", () => {

            txtId.value = detalle.id;
            txtProducto.value = detalle.producto;
            txtCantidad.value = detalle.cantidad;
            txtPrecioU.value = detalle.precioUnitario;
            txtUbicacion.value = detalle.ubicacionId;


            const idEditar = detalle.id;


            console.log("ID Editar", idEditar);

            
        });


        //Creamos el boton Eliminar
        const botonEliminar = document.createElement("button");

        botonEliminar.type = "button";
        botonEliminar.classList.add("btn", "btn-sm", "btn-danger");
        botonEliminar.textContent = "Eliminar";


        //Le asignamos el su evento al boton Eliminar
        botonEliminar.addEventListener("click", () => {
            const idEliminar = detalle.id;

            //Agregamos el id que se elimina al arreglo DetalleEliminar
            DetalleEliminados.push(idEliminar);

            console.log("Arreglo eliminados", DetalleEliminados);

            //Borramos ese elemento del arreglo
            Detalles.splice(detalle, 1);

            //Pintamos la tabla
            MostrarDetalle(DetalleEntrada);

            console.log("ID Eliminar", idEliminar);

            if (Detalles.length == 0) {

                mensajeTabla.textContent = "No hay productos agregadados a esta entrada";
            }
        });
        //Agregamos lo botones al html
        celdaAcciones.appendChild(botonEditar);
        celdaAcciones.appendChild(botonEliminar);
    }

};
