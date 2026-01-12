
var done = 0;
var request = 0;
var table;

function vytvoritTabulku(){
    var r = document.getElementById("pocet-radku");
    var s = document.getElementById("pocet-sloupcu");
    var bunka = 0;
    request = 1;
    if(done == 1 && request == 1 ){
        table.remove();
    }

    table = document.createElement("table");
    var pr = r.value
    var ps = s.value
    for(var i = 0; i < pr; i++) {
        var row = table.insertRow(i);
        for(let j = 0; j < ps; j++) {
            var cell = row.insertCell(j);
            bunka+=1;
            cell.textContent = bunka;
        }
    }
    document.body.appendChild(table);
    done = 1;
    request = 0;
    console.log(done);
    console.log(request);
}