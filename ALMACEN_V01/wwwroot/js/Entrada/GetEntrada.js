document.addEventListener("DOMContentLoaded", () => {
    GetEntrada();
});
let tabla;
function GetEntrada() {
    fetch("https://localhost:7242/Entrada/Get")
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
                        url: "https://cdn.datatables.net/plug-ins/2.3.2/i18n/es-MX.json"
                    },
                    columns:
                        [
                            { data: "id" },
                            { data: "fecha" },
                            { data: "proveedor" },
                            { data: "noFactura" },
                            { data: "notas" },
                            
                            {
                                data: 'id',
                                render: function (data) {
                                    return `
                                    <button class="btn btn-warning btn-sm btnEditar" data-id="${data}">Editar</button>
                                     <button class="btn btn-warning btn-sm btnDetalle">Ver Entradas</button>
                                   
                                   
                                    `;

                                }

                            }


                        ]

                })
        })
        .catch(error => {
            console.log(error);
        });
}

//ACCEDEMOS AL DATATABLE
const table= document.querySelector("#table");

table?.addEventListener("click", (e) => {
    console.log("delegacion");
    const btnEditar = e.target.closest(".btnEditar");
    if (btnEditar) {
        const id = e.target.dataset.id;
        window.location.href =`https://localhost:7242/Entrada/Create?id=${id}`
    }


});
