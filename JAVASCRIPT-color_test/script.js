var platno = document.getElementById("platno")
var kontext = platno.getContext("2d")
var stredKruhuX = 100;
var stredKruhuY = 100;
var color1 = 1;
var color2 = 1;
platno.onmousemove = pohyb;

function pohyb(event) {
    let rect = platno.getBoundingClientRect();
    stredKruhuX = event.clientX - rect.left;
    stredKruhuY = event.clientY - rect.top;
}

function nakresli() {
    var rychlost = document.getElementById("rychlostB")
    var cC = rychlost.value/10;
    kontext.clearRect(0,0,platno.clientWidth,platno.clientHeight);
    kontext.beginPath();
    kontext.arc(stredKruhuX,stredKruhuY,50,0,2*Math.PI);
    if(color1 > 1){
        if(color1 < 10/cC){
            kontext.fillStyle = "red";
            }
    }
    if(color1 > 10/cC){
        if(color1 < 20/cC){
            kontext.fillStyle = "blue";
            }
    }
    if(color1 > 20/cC){
        if(color1 < 30/cC){
            kontext.fillStyle = "green";
            }
    }
    kontext.fill();
    if(color2 > 1){
        if(color2 < 10/cC){
            kontext.fillStyle = "green";
            }
    }
    if(color2 > 10/cC){
        if(color2 < 20/cC){
            kontext.fillStyle = "red";
            }
    }
    if(color2 > 20/cC){
        if(color2 < 30/cC){
            kontext.fillStyle = "blue";
            }
    }
    color1++;
    color2++;
    if(color1 > 30/cC){
        color1 = 1;
    }
    if(color2 > 30/cC){
        color2 = 1;
    }
    kontext.fillRect(200,200,100,100);
    requestAnimationFrame(nakresli);
    
}
nakresli();