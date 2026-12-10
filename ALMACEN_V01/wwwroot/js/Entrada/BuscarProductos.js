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
        console.log(ListProductos);
       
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
const txtIdProducto = document.getElementById("txtProductoId"); 








//DELEGACION DE EVENTOS

//Varible para guardar el id del producto seleccionado
//let idseleccionado;
lista?.addEventListener("click", (e) => {
    const liSeleccionada = e.target.closest(".producto-item");
    if (liSeleccionada) {

        //Obtenemos el texto del producto seleccionado de la lista
        const text = liSeleccionada.textContent;
        //Obtenemos el id del producto seleccionado de la lista
        const idseleccionado = parseInt(liSeleccionada.dataset.id);
        txtIdProducto.value = idseleccionado;

        //Colocamos ese producto de la lista en el input
        txtBuscar.value = text;
        //Vaciamos la lista
        lista.innerHTML = "";
        //Ocultamos la lista
        lista.style.display = "none";
       
    }
})


//Le colocamos el evento input al (input donde buscaremos el producto)
txtBuscar?.addEventListener("input", (e) => {

    Buscar(e.target.value);
   

});


function Buscar(texto) {
    const textLimpio = texto.toLowerCase().trim();
    if (textLimpio.length < 2) {
        lista.innerHTML = "";
        lista.style.display = "none";
        return;
    }


    //Buscamos el producto
    const resultado = ListProductos.filter(p =>
        p.text.toLowerCase().includes(textLimpio)
    );

    //Llamamos a la funcion,esta se encarga de colocar las coincidencias en la lista
    renderizarLista(resultado);
}




function renderizarLista(productos) {

    lista.innerHTML = "";

   
    if (productos.length === 0) {
      /*  const li = document.createElement("li");

        li.textContent = "No se encontraron resultados";
        li.classList.add("sin-resultados");

        lista.appendChild(li);
        */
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