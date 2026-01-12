let table = document.createElement("table");
document.body.appendChild(table);
let popup = new PopupWindow();

class Osoba {
    constructor(jmeno, prijmeni, vek) {
        this.jmeno = jmeno;
        this.prijmeni = prijmeni;
        this.vek = vek;
    }
        toString(){
            return("Jméno: " + this.jmeno + " Příjmení: " + this.prijmeni);
        }
}

function clickButton() {
    let jmeno = document.getElementById("jmeno").value;
    let prijmeni = document.getElementById("prijmeni").value;
    let vek = document.getElementById("vek").value;

   let osoba = new Osoba(jmeno ,prijmeni ,vek);
   let row = table.insertRow();
   let cell = row.insertCell()
   cell.innerText = osoba.toString()
   cell.onclick = function() {
        popup.show(osoba)
   }
}