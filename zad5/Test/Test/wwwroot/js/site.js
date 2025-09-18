// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.




function datachange() {
    let pesel = document.querySelector("#PESEL").value;

    console.log("zmiana");


    if (pesel.length >= 2) {
        let RokUrodzenia = pesel[0] + pesel[1]; 
        const year = new Date().getFullYear();


        if (RokUrodzenia > (year%100)) RokUrodzenia = "19" + RokUrodzenia;
        else RokUrodzenia = "20" + RokUrodzenia;

        document.querySelector("#BirthYear").value = RokUrodzenia;
        document.querySelector("#BirthYear").Placeholder = RokUrodzenia;
    }

    if (pesel.length >= 10) {
        let plec = pesel[9];
        if (plec % 2 == 0) plec = 2;
        else plec = 1;

        document.querySelector("#Gender").value = plec;
        document.querySelector("#Gender").Placeholder = plec;
    }
}