document.addEventListener("DOMContentLoaded",async () => {
  

    await
        FilterLoadDropDown(
            "https://localhost:7242/Entrada/GetDropProveedor",
            "filtroProveedor",
            "Ocurrió un error al mostrar los proveedores"
        );

   await  GetEntrada();
});



const BtnFiltrar = document.getElementById("btnFiltrar");
const BtnLimpiar = document.getElementById("btnLimpiar");

//VARIABLES

const txtFechaInicial = document.getElementById("fechaInicio");
const txtFechaFinal = document.getElementById("fechaFin");
const txtProveedor1 = document.getElementById("filtroProveedor");

BtnFiltrar?.addEventListener("click", async () => {

    await GetEntrada();

});

BtnLimpiar?.addEventListener("click", async () => {

    txtFechaInicial.value = "";
    txtFechaFinal.value = "";
    txtProveedor1.value = "";

    await GetEntrada();
});





let tabla;

async function GetEntrada() {

    try {

        const parametros = new URLSearchParams({
            fechaInicial: txtFechaInicial.value,
            fechaFinal: txtFechaFinal.value,
            proveedorId: txtProveedor1.value
        });

        const response = await fetch( `https://localhost:7242/Entrada/Get?${parametros.toString()}`
        );

        if (!response.ok) {
            throw new Error("Error al obtener las entradas");
        }

        const data = await response.json();

        console.log(data);

        // Si la tabla ya existe, actualizamos sus registros
        if (tabla) {
            tabla.clear();
            tabla.rows.add(data);
            tabla.draw();
            return;
        }

        // Primera inicialización de DataTables
        tabla = new DataTable("#table", {

            data: data,

            language: {
                url: "https://cdn.datatables.net/plug-ins/2.3.2/i18n/es-MX.json"
            },

            columns: [
                {
                    data: "id"
                },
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
                {
                    data: "proveedor"
                },
                {
                    data: "noFactura"
                },
                {
                    data: "notas"
                },
                {
                    data: "id",
                    orderable: false,
                    searchable: false,
                    render: function (data) {
                        return `
                            <div class="d-flex justify-content-center gap-2">
                                <button class="btn btn-editar btn-sm btnEditar"
                                        data-id="${data}">
                                    <i class="bi bi-pencil-square"></i>
                                    Editar
                                </button>

                                <button class="btn btn-eliminar btn-sm btnEliminar"
                                        data-id="${data}">
                                    <i class="bi bi-trash"></i>
                                    Eliminar
                                </button>
                            </div>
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
                    targets: 5,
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


//ACCEDEMOS AL DATATABLE
const table= document.querySelector("#table");

//DELEGACION DE EVEMTOS PARA EL BOTON EDITAR Y ELIMINAR
table?.addEventListener("click", (e) => {
    console.log("delegacion");
    const btnEditar = e.target.closest(".btnEditar");
    if (btnEditar) {
        const id = e.target.dataset.id;
        window.location.href =`https://localhost:7242/Entrada/Create?id=${id}`
    }
    const btnEliminar = e.target.closest(".btnEliminar");
    if (btnEliminar) {
        const id = e.target.dataset.id;
        ConfirmarEliminar('¿Eliminar entrada?', 'Esta acción no se podrá deshacer.', () => Delete(id));
        return;
    }


});




async function Delete(id) {
    try {

        const respuesta = await fetch(`https://localhost:7242/Entrada/DeleteEntrada/${id}`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            }
        });

        const resultado = await respuesta.json();

        if (!respuesta.ok) {
            throw new Error(resultado.mensaje || "Error al eliminar la entrada.");
        }

        Swal.fire({
            icon: 'success',
            title: 'Eliminado',
            text: resultado.mensaje
        });
        await GetEntrada();

    }
    catch (error) {

        Swal.fire({
            icon: 'error',
            title: 'Error',
            text: error.message
        });

    }
}



window.GetEntrada = GetEntrada;