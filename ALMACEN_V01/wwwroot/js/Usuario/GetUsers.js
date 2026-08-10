document.addEventListener("DOMContentLoaded", () => {
    GetUsers();
});
let tabla;
function GetUsers() {
    fetch("https://localhost:7242/Usuario/Get")
        .then(response => {
            if (!response.ok) {
                throw new Error("Error al obtener los productos");
                return;
            }
            return response.json();
        })
        .then(data => {
            console.log(data);

            tabla = new DataTable("#table",
                {
                    data: data,
                    columns:
                        [
                            { data: "id" },
                            { data: "nombre" },
                            { data: "rol" },
                            { data: "activo",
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
                                    <button class="btn btn-warning btn-sm btnPassword">Cambiar Contraseña</button>
                                    
                                    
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