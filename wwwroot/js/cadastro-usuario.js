document.addEventListener("DOMContentLoaded", function () {

    const foto = document.getElementById("foto");
    const preview = document.getElementById("preview");
    const conteudo = document.getElementById("conteudo-imagem");

    foto.addEventListener("change", function () {

        const arquivo = this.files[0];

        if (arquivo) {

            const leitor = new FileReader();

            leitor.onload = function (evento) {
                preview.src = evento.target.result;
                // console.log(evento.target.result)
                preview.style.display = "block";
                conteudo.style.display = "none";
            };

            leitor.readAsDataURL(arquivo);
            console.log(arquivo)

        } else {

            preview.removeAttribute("src");
            preview.style.display = "none";
            conteudo.style.display = "flex";

        }
    });
});