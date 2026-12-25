
document.addEventListener("DOMContentLoaded", async () => {
    const kpiImporte = document.getElementById("kpiValor");
    const kpiTotalProductos = document.getElementById("kpiProductos");
    const kpiPocasPiezas = document.getElementById("kpiBajo");
    const kpiAgotados = document.getElementById("kpiAgotados");

   
       await  GetInventario();

       const data= await ObtenerKpis()
    

  
        kpiImporte.textContent = new Intl.NumberFormat("es-MX", {
            style: "currency",
            currency: "MXN"
        }).format(data.importeTotal);

        kpiTotalProductos.textContent = data.contarProductos;
        kpiPocasPiezas.textContent = data.piezasMinimas;
        kpiAgotados.textContent = data.piezasAgotadas;
    
   
});

let tabla;

let inventarioOriginal = [];

async function GetInventario() {
    try {
        const respuesta = await fetch("https://localhost:7242/Inventario/Get");

        if (!respuesta.ok) {
            throw new Error("Error al obtener el inventario");
        }

        const data = await respuesta.json();
        inventarioOriginal = data;
        console.log(data);

        if (tabla) {
            tabla.clear();
            tabla.rows.add(data);
            tabla.draw();
            return;
        }

        tabla = new DataTable("#table", {
            data: data,
            language: {
                url: "https://cdn.datatables.net/plug-ins/2.3.2/i18n/es-MX.json",
                info: "Mostrando _START_ a _END_ de _TOTAL_ productos",
            },
            columns: [
                { data: "id", visible: false },
                { data: "productoId", visible: false },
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
                    data: "productoId",
                    title: "Acciones",
                    render: function (data) {
                        return `<button class="btn btn-sm btnDetalles" data-id="${data}">Ver detalles</button>`;
                    }
                }
            ],
            columnDefs: [
                {
                    targets: "_all",
                    className: "text-start"
                },
                {
                    targets: 5,
                    className: "text-center"
                }
            ],
            order: [[1, "desc"]],
            autoWidth: false,
            pageLength: 10,
            lengthMenu: [10, 25, 50, 100]
        });

    } catch (error) {
        console.error(error);
    }
}

async function ObtenerKpis() {
    try {
        const respuesta = await fetch(`https://localhost:7242/Inventario/GetKpis`);

        if (!respuesta.ok) {
            throw new Error("Error al obtener las kpis");

        }

        const data = await respuesta.json();
       

        console.log(data);
      
        return data;
      


    } catch (error) {
        Swal.fire({
            icon: 'error',
            title: 'Error',
            text: error.message
        });
    }

}

//DELEGACION DE EVENTOS
document.addEventListener("click", function (e) {

    const tarjeta = e.target.closest(".inventario-kpi[data-filter]");

    if (!tarjeta) return;

    const filtro = tarjeta.dataset.filter;
 

    FiltrarInventario(filtro);

});


//ACTUALIZAMOS DATATBALE DEPENDIENDO DE LA KPI QUE SELECCIONEMOS
function FiltrarInventario(tipo) {

    let datosFiltrados = inventarioOriginal;

    if (tipo === "bajo") {
        datosFiltrados = inventarioOriginal.filter(
            p => p.cantidad > 0 && p.cantidad <= 5
        );
    }
    else if (tipo === "agotados") {
        datosFiltrados = inventarioOriginal.filter(
            p => p.cantidad === 0
        );
    }

    tabla.clear();
    tabla.rows.add(datosFiltrados);
    tabla.draw();

}