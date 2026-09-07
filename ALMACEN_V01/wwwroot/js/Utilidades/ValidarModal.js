function ValidarCreate(ModalGeneral, TituloModal, MensajeModal) {
    ModalGeneral.classList.remove('was-validated');
    ModalGeneral.classList.remove('ModalEditar');
    TituloModal.textContent = '';
    TituloModal.textContent = MensajeModal;
    ModalGeneral.classList.add('ModalCrear');
}

function ValidarUpdate(ModalGeneral, TituloModal, MensajeModal) {
    ModalGeneral.classList.remove('was-validated');
    ModalGeneral.classList.remove('ModalCrear');
    TituloModal.textContent = '';
    TituloModal.textContent = MensajeModal;
    ModalGeneral.classList.add('ModalEditar');
}