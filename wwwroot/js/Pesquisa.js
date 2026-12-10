const usuarios = document.querySelectorAll(".usuario");
const busca = document.getElementById("busca-site");

// PESQUISA

// Pesquisa os usuários de acordo com o texto digitado.
function pesquisarUsuarios() {

    // Obtém o texto digitado, convertendo para letras minúsculas
    // e removendo os espaços do início e do final.
    const textoBusca = busca.value.toLowerCase().trim();

    // Filtra os usuários de acordo com o texto pesquisado.
    usuariosFiltrados = Array.from(usuarios).filter(function (usuario) {

        // Obtém o conteúdo do atributo data-busca.
        const textoUsuario = usuario.dataset.busca.toLowerCase();

        // Retorna true quando o usuário corresponde à pesquisa.
        return textoUsuario.includes(textoBusca);

    });

}

// Realiza a pesquisa enquanto o usuário digita.
busca.addEventListener("input", pesquisarUsuarios);
