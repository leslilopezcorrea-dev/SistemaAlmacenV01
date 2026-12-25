//DATATABLE TABLA INVENTARIO PRINCIAPAL
const table = document.querySelector("#table");

const tableubicaciones = document.querySelector("#tablaUbicaciones");
const modalPrincipal = document.getElementById("modalDetalleInventario");
const modalEntradas = document.getElementById("modalDetalleEntradas");

//VARIABLES DEL SELECT DEL MODAL EXISTENCIA POR UBICACION
const txtUbicacionId = document.getElementById("filtroUbicacionExistencia");

//FILTROS
const btnFiltrarUbicaciones = document.getElementById("btnFiltrarUbicaciones");
const btnLimpiarUbicaciones = document.getElementById("btnLimpiarUbicaciones");


let idProductoDetalles ;

//DELEGACION DE EVENTOS TABLA INVENTARIO PRINCIPAL AL BOTON VER DETALLES
table.addEventListener("click", async(e) => {

    const btnVerDetalles = e.target.closest(".btnDetalles");

    if (btnVerDetalles) {
        const fila = btnVerDetalles.closest("tr");
        const data = tabla.row(fila).data();
        idProductoDetalles = btnVerDetalles.dataset.id;

        //Cargamos los selects
        await FilterLoadDropDown(
            "https://localhost:7242/Inventario/GetDropUbicacion",
            "filtroUbicacionExistencia",
            "Ocurrió un error al mostrar la ubicación"
       ),

            await FilterLoadDropDown(
               "https://localhost:7242/Inventario/GetDropUbicacion",
               "filtroUbicacionKardex",
               "Ocurrió un error al mostrar la ubicación"
            ),

            document.getElementById("detalleNombreProducto").textContent =
            data.producto.toLocaleString("es-MX");

            document.getElementById("detalleExistencia").textContent =
            data.cantidad.toLocaleString("es-MX");

       
        document.getElementById("detalleImporte").textContent =
            formatoMoneda(data.importe);


        //Llamamos lo metodos
        await GetDetalles(idProductoDetalles);

        await CargarAniosKardex(idProductoDetalles);

        await GetKardex(idProductoDetalles);

        MostrarModal("modalDetalleInventario");
    }
});



//DELEGACION DE EVENTOS TABLA UBICACIONES MODAL VER DETALLES
tableubicaciones.addEventListener("click",async (e) => {

    const btnVerEntradas = e.target.closest(".btnEntradas");

    if (btnVerEntradas) {

        const fila = btnVerEntradas.closest("tr");
        const data = tablaDeta.row(fila).data();
        console.log("maquu", data);


      


       // const id = btnVerEntradas.dataset.id;
        modalPrincipal.classList.add("modal-inactivo");
       
        await GetDetalleEntradas(data);
        //GetDetalles(id);
        MostrarModal("modalDetalleEntradas");
    }
});


//EVENTO AL CERRAR EL MODAL ENTRADAS
modalEntradas.addEventListener("hidden.bs.modal", () => {
    modalPrincipal.classList.remove("modal-inactivo");
});

//BOTON FILTRAR EXISTENCIAS POR UBICACION
btnFiltrarUbicaciones.addEventListener("click", () => {
    GetDetalles(idProductoDetalles);
});



//BOTON LIMPIAR EXISTENCIAS POR UBICACION
btnLimpiarUbicaciones.addEventListener("click", () => {

    txtUbicacionId.value = "";
    GetDetalles(idProductoDetalles);
});

//BOTON FILTRAR KARDEX
document.getElementById("btnFiltrarKardex").addEventListener("click", () => {

    const mes = document.getElementById("filtroMes").value;
    const anio = document.getElementById("filtroAnio").value;
    const ubicacionId = document.getElementById("filtroUbicacionKardex").value;

    GetKardex(idProductoDetalles, mes, anio, ubicacionId);

});

//BOTON LIMPIAR CARDEX
document.getElementById("btnLimpiarKardex").addEventListener("click", () => {

   

    GetKardex(idProductoDetalles);

});



//GET DETALLES PRODUCTOS UBICACIONES MODAL
let tablaDeta;

async function GetDetalles(id) {
    try {
        const respuesta = await fetch(`https://localhost:7242/Inventario/GetDetalleProducto?ProductoId=${id}&UbicacionId=${txtUbicacionId.value}`);

        if (!respuesta.ok) {
            throw new Error("Error al obtener el inventario");
        }

        const data = await respuesta.json();
        
        console.log(data);

        if (tablaDeta) {
            tablaDeta.clear();
            tablaDeta.rows.add(data);
            tablaDeta.draw();
            return;
        }

        tablaDeta = new DataTable("#tablaUbicaciones", {
            data: data,
            language: {
                url: "https://cdn.datatables.net/plug-ins/2.3.2/i18n/es-MX.json"
            },
            columns: [
                
                { data: "ubicacion" },
                { data: "entradas" },
                { data: "cantidad" },
                {
                    data: "importe",
                    render: function (data) {
                        return new Intl.NumberFormat('es-MX', {
                            style: 'currency',
                            currency: 'MXN'
                        }).format(data);
                    }
                },
                {
                    data: null, title: "Acciones",
                    render: function () {
                        return `
                                    <button class="btn btn-sm btnEntradas">Ver Entradas</button> `;

                    }

                },
                
            ],
            columnDefs: [
                {
                    targets: "_all",
                    className: "text-center"
                }
            ],
            order: [[1, "desc"]],
            autoWidth: false,
            pageLength: 10,
            lengthMenu: [10, 25, 50, 100]
        });

    } catch (error) {
        console.error(error);
    }
}
//GET KARDEX AÑOS
async function CargarAniosKardex(productoId) {

    try {
        const response = await fetch(
            `https://localhost:7242/Inventario/GetAnioInicialKardex?productoId=${productoId}`
        );

        if (!response.ok) {
            throw new Error("Error al consultar los años.");
        }

        const anioInicial = await response.json();

        const selectAnio = document.getElementById("filtroAnio");

        selectAnio.innerHTML = "";

        const anioActual = new Date().getFullYear();

        for (let anio = anioActual; anio >= anioInicial; anio--) {
            selectAnio.add(new Option(anio, anio));
        }

    } catch (error) {
        console.error(error);
    }
}


//GET KARDEX 
async function GetKardex(productoId, mes = "", anio = "", ubicacionId = "") {

    try {

        const parametros = new URLSearchParams({
            productoId,
            mes,
            anio,
            ubicacionId
        });

        const response = await fetch(`https://localhost:7242/Inventario/GetKardex?${parametros}`);

        if (!response.ok) {
            throw new Error("Error al consultar el Kardex.");
        }

        const data = await response.json();

        // Seleccionar periodo devuelto por backend
        document.getElementById("filtroMes").value = data.mes;
        document.getElementById("filtroAnio").value = data.anio;

        ConstruirTablaKardex(data.movimientos);

    } catch (error) {
        console.error(error);
    }
}


let tablaKardex;

function ConstruirTablaKardex(data) {

    if ($.fn.DataTable.isDataTable("#tablaKardex")) {
        tablaKardex.clear().rows.add(data).draw();
        return;
    }

    tablaKardex = new DataTable("#tablaKardex", {
        data: data,
        language: {
            url: "https://cdn.datatables.net/plug-ins/2.3.2/i18n/es-MX.json",
            info: "Mostrando _START_ a _END_ de _TOTAL_ movimientos",
        },
        order: [],
        columns: [
            {
                data: "fecha",
                render: function (data) {
                    return new Date(data).toLocaleDateString("es-MX");
                }
            },
            { data: "tipoMovimiento" },
            { data: "referencia" },
            { data: "ubicacion" },
            {
                data: "entrada",
                className: "text-end",
                render: data => Number(data).toLocaleString("es-MX")
            },
            {
                data: "salida",
                className: "text-end",
                render: data => Number(data).toLocaleString("es-MX")
            },
            {
                data: "precioUnitario",
                className: "text-end",
                render: data => formatoMoneda(data)
            },
            {
                data: "importe",
                className: "text-end",
                render: data => formatoMoneda(data)
            },
            {
                data: "existencia",
                className: "text-end",
                render: data => Number(data).toLocaleString("es-MX")
            }
        ]
    });
}




//GET MODAL DETALLE ENTRADAS
async function GetDetalleEntradas(datos) {

    try {
        const response = await fetch(`https://localhost:7242/Inventario/GetEntradas?productoId=${datos.productoId}&ubicacionId=${datos.ubicacionId}`);

        if (!response.ok) {
            throw new Error("No se pudieron obtener las entradas.");
        }

        const data = await response.json();


        const tbody = document.getElementById("tbodyDetalleEntradas");

        tbody.innerHTML = "";

        let totalCantidad = 0;
        let totalDisponible = 0;
        let totalImporte = 0;

        data.forEach(entrada => {

            totalCantidad += entrada.cantidad;
            totalDisponible += entrada.disponible;
            totalImporte += entrada.importe;

            const fila = document.createElement("tr");

            fila.innerHTML = `
                <td>${entrada.factura}</td>
                <td>${new Date(entrada.fecha).toLocaleDateString("es-MX")}</td>
                <td class="text-center">${entrada.cantidad.toLocaleString("es-MX")}</td>
                <td class="text-center">${entrada.disponible.toLocaleString("es-MX")}</td>
                <td class="text-center">${formatoMoneda(entrada.precioUnitario)}</td>
                <td class="text-center">${formatoMoneda(entrada.importe)}</td>
            `;

            tbody.appendChild(fila);
        });

        //Actualizar Encabezado
        document.getElementById("detalleEntradaProducto").textContent =
            datos.producto.toLocaleString("es-MX");

        document.getElementById("detalleEntradaUbicacion").textContent =
            datos.ubicacion.toLocaleString("es-MX");



        // Actualizar totales
        document.getElementById("totalCantidadEntradas").textContent =
            totalCantidad.toLocaleString("es-MX");

        document.getElementById("totalDisponibleEntradas").textContent =
            totalDisponible.toLocaleString("es-MX");

        document.getElementById("totalImporteEntradas").textContent =
            formatoMoneda(totalImporte);

        // Mostrar mensaje cuando no existan entradas
        if (data.length === 0) {
            tbody.innerHTML = `
                <tr>
                    <td colspan="6" class="text-center text-muted py-3">
                        No hay entradas disponibles en esta ubicación.
                    </td>
                </tr>
            `;
        }

    } catch (error) {
        console.error("Error:", error);
    }
}






// Formato de moneda
function formatoMoneda(valor) {
    return Number(valor).toLocaleString("es-MX", {
        style: "currency",
        currency: "MXN"
    });
}