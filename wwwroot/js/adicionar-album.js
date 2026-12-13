document.addEventListener("DOMContentLoaded", function () {

    // Se houver erro em um campo dentro de uma seção recolhida, abre a seção.
    document.querySelectorAll(".field-validation-error").forEach(function (mensagem) {
        if (mensagem.textContent.trim() !== "") {
            const secao = mensagem.closest("details");
            if (secao) {
                secao.open = true;
            }
        }
    });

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

    // Mostra apenas músicas que pertencem aos artistas selecionados.
    const artistas = document.getElementById("artistas-album");
    const musicas = document.getElementById("musicas-album");

    if (artistas && musicas) {
        function filtrarMusicas() {
            const artistasSelecionados = Array.from(artistas.selectedOptions)
                .map(opcao => opcao.value);

            Array.from(musicas.options).forEach(opcao => {
                const artistasDaMusica = opcao.dataset.artistas
                    ? opcao.dataset.artistas.split(",")
                    : [];

                const pertenceAoArtista = artistasSelecionados.length > 0 &&
                    artistasDaMusica.some(id => artistasSelecionados.includes(id));

                opcao.hidden = !pertenceAoArtista;
                opcao.disabled = !pertenceAoArtista;

                if (!pertenceAoArtista)
                    opcao.selected = false;
            });
        }

        artistas.addEventListener("change", filtrarMusicas);
        filtrarMusicas();
    }
});