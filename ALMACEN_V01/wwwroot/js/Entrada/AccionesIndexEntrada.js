document.addEventListener("DOMContentLoaded", async () => {

   
});


//VARIABLES

const BtnFiltrar = document.getElementById("btnFiltrar");


BtnFiltrar.addEventListener("click", () => {


    try {
        const respuesta = await fetch(`https://localhost:7242/Entrada/GetEntrada/${id}`);

        if (!respuesta.ok) {
            throw new Error("Error al obtener el detalle");

        }

        const data = await respuesta.json();
        Entradas = data;
        return data;



    } catch (error) {
        Swal.fire({
            icon: 'error',
            title: 'Error',
            text: error.message
        });
    }

});