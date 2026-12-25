document.addEventListener("DOMContentLoaded", () => {
    GetCentroC();
});
let tabla;
function GetCentroC() {
    fetch("https://localhost:7242/CentroC/Get")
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
                        info: "Mostrando _START_ a _END_ de _TOTAL_ centros",
                    },
                    columns:
                        [
                            { data: "id" },
                            { data: "nombre" },
                            { data: "descripcion" },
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