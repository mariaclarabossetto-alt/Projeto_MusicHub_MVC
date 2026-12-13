(() => {
    const formulario = document.getElementById("form-busca");
    const busca = document.getElementById("busca-site");
    const filtro = document.getElementById("tipo-midia");
    const resultados = document.getElementById("resultados-busca");
    if (!formulario || !busca || !filtro || !resultados) return;

    let ultimaPesquisa = 0;
    let temporizador;

    async function pesquisarMidias() {
        const termo = busca.value.trim();
        if (!termo && !filtro.value) {
            resultados.hidden = true;
            resultados.innerHTML = "";
            return;
        }
        const pesquisaAtual = ++ultimaPesquisa;
        const parametros = new URLSearchParams(new FormData(formulario));
        try {
            const resposta = await fetch(`${formulario.action}?${parametros}`, {
                headers: { "X-Requested-With": "XMLHttpRequest" }
            });
            if (!resposta.ok) throw new Error("Falha na pesquisa");
            const html = await resposta.text();
            if (pesquisaAtual === ultimaPesquisa) {
                resultados.innerHTML = html;
                resultados.hidden = false;
            }
        } catch {
            if (pesquisaAtual === ultimaPesquisa) {
                resultados.innerHTML = '<p class="pesquisa-vazia">Não foi possível realizar a pesquisa.</p>';
                resultados.hidden = false;
            }
        }
    }

    busca.addEventListener("input", () => {
        clearTimeout(temporizador);
        temporizador = setTimeout(pesquisarMidias, 250);
    });
    filtro.addEventListener("change", pesquisarMidias);
    formulario.addEventListener("submit", evento => {
        evento.preventDefault();
        pesquisarMidias();
    });
    document.addEventListener("click", evento => {
        if (!formulario.contains(evento.target) && !resultados.contains(evento.target))
            resultados.hidden = true;
    });
    busca.addEventListener("keydown", evento => {
        if (evento.key === "Enter") {
            const primeiroResultado = resultados.querySelector("a");
            if (primeiroResultado && !resultados.hidden) { evento.preventDefault(); primeiroResultado.click(); }
        }
    });
    busca.addEventListener("focus", () => {
        if (resultados.innerHTML.trim()) resultados.hidden = false;
    });
})();
