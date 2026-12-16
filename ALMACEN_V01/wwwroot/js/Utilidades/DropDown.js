

//DROPDOWN
async function LoadDropDown(url, SelectId, MessageError) {
    try {
        const response = await fetch(url);
        if (!response.ok) {
            throw new Error(MessageError);
        }

        const data = await response.json();
        const select = document.getElementById(SelectId);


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



    } catch (error) {

        console.error(error);

    }
}








//DROPDOWN
async function FilterLoadDropDown(url, SelectId, MessageError) {
    try {
        const response = await fetch(url);
        if (!response.ok) {
            throw new Error(MessageError);
        }

        const data = await response.json();
        const select = document.getElementById(SelectId);


        select.replaceChildren();

        const optionInicial = document.createElement("option");
        optionInicial.selected = true;
       /* optionInicial.disabled = true;*/
        optionInicial.value = "";
        optionInicial.textContent = "TODOS...";

        select.appendChild(optionInicial);


        data.forEach(item => {

            const option = document.createElement("option");
            option.value = item.value;
            option.textContent = item.text;

            select.appendChild(option);

        });



    } catch (error) {

        console.error(error);

    }
}
