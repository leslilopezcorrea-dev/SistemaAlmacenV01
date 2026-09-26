function ConfirmarEliminar(title, mensaje, callback) {
    Swal.fire({

        title: title,
        text: mensaje,
        icon: 'warning',
        background: '#ffffff',
        showCancelButton: true,
        confirmButtonText: 'Eliminar',
        cancelButtonText: 'Cancelar'

    }).then(result => {

        if (result.isConfirmed) {

            callback();

        }

    });

}