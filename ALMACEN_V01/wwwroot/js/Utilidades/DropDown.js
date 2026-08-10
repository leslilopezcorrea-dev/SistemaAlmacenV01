document.addEventListener("DOMContentLoaded", () => {
    //



});

//DROPDOWN
function LoadDropDown(url, SelectId) {
    fetch(url)
        .then(response => {
            if (!response.ok) {
                throw new Error("Ocurrio un error al traer los roles");
            }
            return response.json();
        })
        .then(data => {

            console.log(data);

            let select = document.getElementById(SelectId);

            select.replaceChildren();

            const optionInicial = document.createElement("option");
            optionInicial.selected = true;
            optionInicial.disabled = true;
            optionInicial.value = "";
            optionInicial.textContent = "Elige una opción...";

            select.appendChild(optionInicial);


            data.forEach(item => {

                const option = document.createElement("option");
                option.value = item.value;
                option.textContent = item.text;

                select.appendChild(option);

            });



        })
        .catch(error => {
            console.log(error);
        });
}