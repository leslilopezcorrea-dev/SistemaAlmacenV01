document.addEventListener("DOMContentLoaded", () => {
    GetMaquina();
});
let tabla;
function GetMaquina() {
    fetch("https://localhost:7242/Maquina/Get")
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
                        info: "Mostrando _START_ a _END_ de _TOTAL_ maquinas",
                    },
                    columns:
                        [
                            { data: "id", visible: false },
                            { data: "modelo", visible: false },
                            { data: "noEconomico", visible: false },
                            { data: "maquina",  title:"Máquina"},
                            { data: "serie", title: "Serie" },
                            {
                                data: "activa", title:"Activa",
                                render: function (data) {
                                    return data 
                                        ? `<span class="badge bg-success">Activo</span>`
                                        : `<span class="badge bg-danger">Inactivo</span>`;

                                }
                            },
                            {
                                data: null, title:"Acciones",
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