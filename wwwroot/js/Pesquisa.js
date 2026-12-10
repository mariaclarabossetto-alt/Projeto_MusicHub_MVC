const formulario = document.getElementById("form-busca");
const busca = document.getElementById("busca-site");
const filtro = document.getElementById("tipo-midia");
const resultados = document.getElementById("resultados-busca");
let ultimaPesquisa = 0;

async function pesquisarMidias() {
    const pesquisaAtual = ++ultimaPesquisa;
    resultados.hidden = !busca.value.trim() && !filtro.value;
    if (resultados.hidden) return;

    const parametros = new URLSearchParams(new FormData(formulario));
    try {
        const resposta = await fetch(formulario.action + "?" + parametros);
        if (!resposta.ok) throw new Error();
        const html = await resposta.text();
        if (pesquisaAtual === ultimaPesquisa) resultados.innerHTML = html;
    } catch {
        if (pesquisaAtual === ultimaPesquisa)
            resultados.textContent = "Não foi possível pesquisar.";
    }
}

if (formulario) {
    busca.addEventListener("input", pesquisarMidias);
    filtro.addEventListener("change", pesquisarMidias);
    formulario.addEventListener("submit", function (evento) {
        evento.preventDefault();
        pesquisarMidias();
    });
}
