document.addEventListener("DOMContentLoaded", () => {
    ObtenerProductos();
   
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

//VARIABLES PARA ACCEDER A LA LISTA DE PRODUCTOS
const lista = document.getElementById("listaProductos");
const txtBuscar = document.getElementById("txtProducto");

//DELEGACION DE EVENTOS
let idseleccionado;
lista.addEventListener("click", (e) => {
    const liSeleccionada = e.target.closest(".producto-item");
    if (liSeleccionada) {
        const text = liSeleccionada.textContent;
        idseleccionado = parseInt(liSeleccionada.dataset.id);
        txtBuscar.value = text;
        lista.innerHTML = "";
        lista.style.display = "none";
        console.log("delegacion", text, idseleccionado)
    }
})



txtBuscar.addEventListener("input", (e) => {

    Buscar(e.target.value);
    console.log("Evento inpit", ListProductos);
    console.log("Evento e", e.target.value);

});

function Buscar(texto) {
    const textLimpio = texto.toLowerCase().trim();
    if (textLimpio.length < 2) {
        lista.innerHTML = "";
        lista.style.display = "none";
        return;
    }

    const resultado = ListProductos.filter(p =>
        p.text.toLowerCase().includes(textLimpio)
    );

    renderizarLista(resultado);
}




function renderizarLista(productos) {

    lista.innerHTML = "";
    console.log("longitud", productos.length);
    if (productos.length === 0) {
        const li = document.createElement("li");

        li.textContent = "No se encontraron resultados";
        li.classList.add("sin-resultados");

        lista.appendChild(li);
        lista.style.display = "none";
        return;
    }
    lista.style.display = "block";
    
        productos.forEach(p => {
            const li = document.createElement("li");
            li.textContent = p.text;
            li.dataset.id = p.value;
            li.classList.add("producto-item")
        

            lista.appendChild(li);
        });
    

}