var a = 0;
var b = 0;
var c = 0;
var h = 1;

function zvysitA(){
    a++;
    console.log("a =", a);
}

function zvysitB(){
    b++;
    console.log("b =", b);
}

function vypsatCisla(){
    console.log("a =", a, "b =", b, "násobek =", (a*b));
    c = a*b;
    while(h<=c){
        console.log()
        console.log(h);
        h++;
        h++;
    }
}

function resetovat(){
    a = 0;
    b = 0;
    c = 0;
    h = 1;
    console.log("a = 0, b = 0")
}