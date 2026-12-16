


//VARIABLES DEL FORMULARIO ENTRADA
const txtIdEntrada = document.getElementById("txtidEntrada");
const txtFecha = document.getElementById("txtFecha");
const txtProveedor = document.getElementById("txtProveedor");
const txtNoFactura = document.getElementById("txtNoFactura");
const txtNotas = document.getElementById("txtNotas");



//VARIABLES DEL FORMULARIO DETALLE
const txtId = document.getElementById("txtidDetalleEntrada");
const txtProducto = document.getElementById("txtProducto");
const txtProductoId = document.getElementById("txtProductoId");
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
//CANCELAMOS LOS DETALLES
const btnCancelarD = document.getElementById("btnCancelarDetalle");
//VALIDAMOS EL FORM
const formEntrada = document.getElementById("formEntrada");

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
//
document.addEventListener("DOMContentLoaded", async () => {
    await Promise.all([
        LoadDropDown(
            "https://localhost:7242/Entrada/GetDropUbicacion",
            "txtUbicacion",
            "Ocurrió un error al mostrar la ubicación"
        ),

        LoadDropDown(
            "https://localhost:7242/Entrada/GetDropProveedor",
            "txtProveedor",
            "Ocurrió un error al mostrar los proveedores"
        ),
        FilterLoadDropDown(
            "https://localhost:7242/Entrada/GetDropProveedor",
            "filtroProveedor",
            "Ocurrió un error al mostrar los proveedores"
        )
    ]);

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


btnCancelarD.addEventListener("click", () => {
    LimpiarDetallesForm();
    btnGuardarDetalle.textContent = "Agregar";
});



btnGuardarDetalle?.addEventListener("click", () => {

    if (!ValidarForm("Form2")) {
        return;
    }
    

        let detalle =
        {
            id: parseInt(txtId.value) || 0,
            productoId: parseInt(txtProductoId.value),
            producto: txtProducto.value,
            cantidad: parseFloat(txtCantidad.value),
            precioUnitario: parseFloat(txtPrecioU.value),
            ubicacionId: parseInt(txtUbicacion.value),
            ubicacion: txtUbicacion.options[txtUbicacion.selectedIndex].text,

        }

        if (!idEntrada) {

            AgregarDetalle(detalle);
            LimpiarDetallesForm();
        }
        else {
            UpdateDetalle(detalle);
            LimpiarDetallesForm();
        
    }

   
});

btnSave.addEventListener("click", () => {
    if (!ValidarForm("Form1")) {
        return;
    } 
        Save();
        btnGuardarDetalle.textContent = "Agregar";
    

});




//Esta funcíon agrega un nuevo detalle al la tabla DETALLES
function AgregarDetalle(detalle) {
  
    DetalleEntrada.push(detalle);
    MostrarDetalle(DetalleEntrada);

    if (DetalleEntrada.length > 0) {

        mensajeTabla.textContent = "";
    }
  
}

//Esta funcion edita el detalle que seleccionamos
function UpdateDetalle(detalle) {

    if (detalle.id == 0) {

        AgregarDetalle(detalle);
    }
    let EditarDetalle = DetalleEntrada.find(p=>p.id==detalle.id);

    if (EditarDetalle) {
        EditarDetalle.producto = detalle.producto;
        EditarDetalle.productoId = detalle.productoId;
        EditarDetalle.cantidad = detalle.cantidad;
        EditarDetalle.precioUnitario = detalle.precioUnitario;
        EditarDetalle.ubicacionId = detalle.ubicacionId;
        EditarDetalle.ubicacion = detalle.ubicacion;

    }
    console.log("ARREGLO MODIFICADO", DetalleEntrada);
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

        let celdaImporte = nuevaFila.insertCell(3);
        celdaImporte.textContent = "$";

        let celdaUbicacion = nuevaFila.insertCell(4);
        celdaUbicacion.textContent = detalle.ubicacion;

       
        let celdaAcciones = nuevaFila.insertCell(5);
        

        if (Detalles.length == 0) {

            mensajeTabla.textContent = "No hay productos agregadados a esta entrada";
        }
        else {
            mensajeTabla.textContent = "";
        }

        console.log(indice);
        BtnDetalles(Detalles,celdaAcciones,indice);
        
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
            text: 'La entrada se guardó correctamente'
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


//OBTENER ENTRADA PARA EDITAR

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
function BtnDetalles(Detalles,  celdaAcciones,indice) {

    
    const detalle = Detalles[indice];

    
   
    //si no hay un id de entrada creamos el boton Eliminar ya que estaremos CREANDO un objeto
    if (!idEntrada ) {

        //Creamos el boton
        const botonEliminar = document.createElement("button");
        
        botonEliminar.type = "button";
        botonEliminar.classList.add("btn", "btn-sm", "btnEliminar");
        botonEliminar.textContent = "Eliminar";

        //Creamos el evento del boton eliminar
        botonEliminar.addEventListener("click", () => {

            
            Detalles.splice(indice, 1);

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
        botonEditar.classList.add("btn", "btn-sm", "btnEditar");
        botonEditar.textContent = "Editar";

      //  console.log("idde", detalle.productoId);
        //Le asignamos su evento al boton Editar
        botonEditar.addEventListener("click", () => {

            btnGuardarDetalle.textContent = "Guardar";

            txtId.value = detalle.id;
            txtProductoId.value = detalle.productoId;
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
        botonEliminar.classList.add("btn", "btn-sm", "btnEliminar");
        botonEliminar.textContent = "Eliminar";


        //Le asignamos el su evento al boton Eliminar
        botonEliminar.addEventListener("click", () => {
            
           const idEliminar = detalle.id;
            //Agregamos el id que se elimina al arreglo DetalleEliminar
            DetalleEliminados.push(idEliminar);

            

        

            const indiceBuscado = Detalles.findIndex(d => d.id == idEliminar);

            //Borramos ese elemento del arreglo
            Detalles.splice(indiceBuscado, 1);

            

            //Pintamos la tabla
            MostrarDetalle(DetalleEntrada);

            

            if (Detalles.length == 0) {

                mensajeTabla.textContent = "No hay productos agregadados a esta entrada";
            }
        });
        //Agregamos lo botones al html
        celdaAcciones.appendChild(botonEditar);
        celdaAcciones.appendChild(botonEliminar);
    }

};

function LimpiarDetallesForm() {
    txtId.value = "";
    txtProductoId.value = "";
    txtProducto.value = "";
    txtCantidad.value = "";
    txtPrecioU.value = "";
    txtUbicacion.value = "";
}