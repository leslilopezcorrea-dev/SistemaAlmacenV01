document.addEventListener("DOMContentLoaded", () => {
    GetReceptor();
});
let tabla;
function GetReceptor() {
    fetch("https://localhost:7242/Receptor/Get")
        .then(response => {
            if (!response.ok) {
                throw new Error("Error al obtener los proveedores");
                return;
            }
            return response.json();
        })
        .then(data => {
            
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
                        info: "Mostrando _START_ a _END_ de _TOTAL_ receptores",
                    },
                    columns:
                        [
                            { data: "id", visible:false },
                            { data: "nombre" },
                            { data: "area" },
                            
                            {
                                data: "activo",
                                render: function (data) {
                                    return data
                                        ? `<span class="badge bg-success">Activo</span>`
                                        : `<span class="badge bg-danger">Inactivo</span>`;

                                }
                            },
                            {
                                data: null,
                                render: function () {
                                    return `
                                    <button class="btn btn-warning btn-sm btnEditar">Editar</button>
                                   
                                   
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