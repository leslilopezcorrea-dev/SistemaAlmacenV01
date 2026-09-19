

function ValidarForm(FormSeleccionado) {
    const Form = document.getElementById(FormSeleccionado);
    const campos = Form.querySelectorAll('input', 'select', 'textarea');
    let seccionValida = true;
 
    campos.forEach(campo => {
        if (!campo.checkValidity()) {
            seccionValida = false;
        } 
    });


    console.log("Entramos al validar", seccionValida);
    if (seccionValida) {
        Form.classList.remove('was-validated');

        return seccionValida;

    } else {
        Form.classList.add('was-validated');
        return seccionValida;
    }
}