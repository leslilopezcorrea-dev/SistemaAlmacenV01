document.addEventListener("DOMContentLoaded", () => {
    GetInventario();




});


let tabla;
function GetInventario() {
    fetch("https://localhost:7242/Inventario/Get")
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
                            { data: "id", visible: false },
                            { data: "producto" },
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
                                    <button class="btn btn-sm btnDetalles">Ver detalles</button>
                                   
                                   
                                    `;

                                }

                            }


                        ],

                    columnDefs: [
                        {
                            targets: "_all",
                            className: "text-center"
                        },
                        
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