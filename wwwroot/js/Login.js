const campoSenha = document.getElementById("senha");
const botaoMostrarSenha = document.getElementById("mostrar-senha");
const iconeOlho = document.getElementById("icone-olho");

botaoMostrarSenha.addEventListener("click", () => {

    if (campoSenha.type === "password") {

        campoSenha.type = "text";

        iconeOlho.src = "/imgs/Imagens/Olho_fechado.svg";
        iconeOlho.alt = "Ocultar senha";

    } else {

        campoSenha.type = "password";

        iconeOlho.src = "/imgs/Imagens/Icone-olho.svg";
        iconeOlho.alt = "Mostrar senha";

    }

});


// POP UP CADASTRO
document.addEventListener("DOMContentLoaded", function () {
    const abrirPopup = document.getElementById("abrir-popup-cadastro");
    const fecharPopup = document.getElementById("fechar-popup-cadastro");
    const popup = document.getElementById("popup-cadastro");

    if (abrirPopup && popup) {
        abrirPopup.addEventListener("click", function () {
            popup.classList.add("ativo");
        });
    }

    if (fecharPopup && popup) {
        fecharPopup.addEventListener("click", function () {
            popup.classList.remove("ativo");
        });
    }

    if (popup) {
        popup.addEventListener("click", function (event) {
            if (event.target === popup) {
                popup.classList.remove("ativo");
            }
        });
    }

    document.addEventListener("keydown", function (event) {
        if (event.key === "Escape" && popup.classList.contains("ativo")) {
            popup.classList.remove("ativo");
        }
    });
});