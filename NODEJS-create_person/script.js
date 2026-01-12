const jmena = ["Jan", "Petr", "Jana", "Marie", "Josef", "Pavel", "Martin", "Jaroslav", "Tomáš", "Miroslav", "Eva", "Hana", "Anna", "Zdeněk", "František", "Milan", "Michal", "Lenka", "Kateřina", "Lucie"];
const prijmeni = ["Novák", "Svoboda", "Novotný", "Dvořák", "Černý", "Procházka", "Kučera", "Veselý", "Horák", "Němec", "Marek", "Pokorný", "Král", "Šimek", "Beneš", "Fiala", "Sedláček", "Krejčí", "Mareš", "Vaněk"];

function jmenaPr() {
    const randomName = jmena[Math.floor(Math.random() * jmena.length)];
    const randomLastName = prijmeni[Math.floor(Math.random() * prijmeni.length)];
    const randomId = Math.floor(Math.random() * (1000 - 0) + 0);
    return { jmena: randomName, prijmeni: randomLastName, id: randomId};
}

function send() {
    fetch("http://localhost:7707/insert",
        {
            headers: {
                'content-type': 'application/json'
            },
            method:"post",
            body: JSON.stringify(jmenaPr())
        }
    )
}