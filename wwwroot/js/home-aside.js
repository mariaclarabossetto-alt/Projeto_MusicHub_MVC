// CONTROLE 

botaoEsconder = document.getElementById("botao-minimizar");
aside = document.getElementById("player");
botaoMostrar = document.getElementById("botao-mostrar")



botaoEsconder.addEventListener("click", function () {
    aside.classList.add("oculto");
    botaoMostrar.classList.remove("oculto");
})

botaoMostrar.addEventListener("click", function () {
    botaoMostrar.classList.add("oculto");
    aside.classList.remove("oculto");
})

async function AlternarOculto(_id, _tipo) {

    console.log(_id);
    console.log(_tipo);

    botaoMostrar.classList.add("oculto");
    aside.classList.remove("oculto");

    if (_tipo == "Album") {

        const request = await fetch("/home/GetMediaInfo", {
            method: 'Post',
            headers:
            {
                'Content-Type': 'application/x-www-form-urlencoded'
            },
            body: new URLSearchParams(
                {
                    id: _id,
                    tipo: _tipo
                }
            )
        });

        var data = request.json();
        console.log(data);
    }


}