document.addEventListener("DOMContentLoaded", () => {
    ObtenerProductos();
    console.log(ListProductos);
});


let ListProductos = [];
async function ObtenerProductos() {
    try {
        const respuesta = await fetch("https://localhost:7242/Entrada/GetDropProducto");

        if (!respuesta.ok) {
            throw new Error("Error al obtener los productos");
        }
        const data = await respuesta.json();
        ListProductos = data;
    } catch(error)
    {
        Swal.fire({
            icon: 'error',
            title: 'Error',
            text: error.message
        });
    }
}