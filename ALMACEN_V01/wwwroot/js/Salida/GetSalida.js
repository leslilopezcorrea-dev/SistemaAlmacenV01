document.addEventListener("DOMContentLoaded",async () => {


    await
    FilterLoadDropDown(
        "https://localhost:7242/Salida/DropDownReceptor",
        "filtroReceptor",
        "Ocurrió un error al mostrar los Receptores"
    );
    await GetSalida();
});


const BtnFiltrar = document.getElementById("btnFiltrar");
const BtnLimpiar = document.getElementById("btnLimpiar");

//VARIABLES

const txtFechaInicial = document.getElementById("fechaInicio");
const txtFechaFinal = document.getElementById("fechaFin");
const txtReceptor = document.getElementById("filtroReceptor");

BtnFiltrar.addEventListener("click", async() => {

   await GetSalida();

});

BtnLimpiar.addEventListener("click",async () => {

    txtFechaInicial.value = "";
    txtFechaFinal.value = "";
    txtReceptor.value = "";

   await GetSalida();
});









let tabla;
async function GetSalida() {



    const parametros = new URLSearchParams({
        fechaInicial: txtFechaInicial.value,
        fechaFinal: txtFechaFinal.value,
        receptorId: txtReceptor.value
    });



    await fetch(`https://localhost:7242/Salida/Get?${parametros.toString()}`)
        .then(response => {
            if (!response.ok) {
                throw new Error("Error al obtener las categorias");
                return;
            }
            return response.json();
        })
        .then(data => {
            console.log(data);
            if (tabla) {
                tabla.clear();
                tabla.rows.add(data);
                tabla.draw();
                return;
            }

            tabla = new DataTable("#table",
                {
                    data: data,
                    language: {
                        url: "https://cdn.datatables.net/plug-ins/2.3.2/i18n/es-MX.json",
                         info: "Mostrando _START_ a _END_ de _TOTAL_ salidas",
                    },
                   
                    columns:
                        [
                            { data: "id" },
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
                            { data: "receptor" },
                            { data: "descripcion" },


                            {
                                data: 'id',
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
                            targets: 4,
                            className: "text-center"
                        }
                    ],

                    order: [[1, "desc"]],

                    autoWidth: false,

                    pageLength: 10,

                    lengthMenu: [10, 25, 50, 100]

                });
        })
        .catch(error => {
            console.log(error);
        });
}


//ACCEDEMOS AL DATATABLE
const table = document.querySelector("#table");

table?.addEventListener("click", (e) => {
    console.log("delegacion");
    const btnEditar = e.target.closest(".btnEditar");
    if (btnEditar) {
        const id = e.target.dataset.id;
        window.location.href = `https://localhost:7242/Salida/Create?id=${id}`
    }
   const btnEliminar = e.target.closest(".btnEliminar");
    if (btnEliminar) {
        const id = e.target.dataset.id;
        ConfirmarEliminar('¿Eliminar salida?', 'Esta acción no se podrá deshacer.', () => Delete(id));
        return;
    }
    

});

async function Delete(id) {
    try {

        const respuesta = await fetch(`https://localhost:7242/Salida/DeleteSalida/${id}`,
            {
                method: 'POST',
                headers:
                {
                    'Content-Type': 'application/json'
                },



            })

        if (!respuesta.ok) {
            const mensaje = await respuesta.text();
            throw new Error(mensaje || "Error al eliminar la salida")
        }

        Swal.fire({
            icon: 'success',
            title: 'Eliminado',
            text: 'La salida se eliminó correctamente'
        });
    }
    catch (error) {
        Swal.fire({
            icon: 'error',
            title: 'Error',
            text: error.message
        });
    }
}
