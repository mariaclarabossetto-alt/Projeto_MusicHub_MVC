document.addEventListener("click", (e) => {
    const icone = e.target.closest(".fa-circle-plus, .fa-circle-check");
    if (!icone) return;

    e.stopPropagation(); // Impede que o clique dispare a reprodução do card

    // Reinicia e dispara a animação
    icone.classList.remove("animacao-adicionado");
    void icone.offsetWidth;
    icone.classList.add("animacao-adicionado");

    // Alterna entre "+" (fa-circle-plus) e "✔" (fa-circle-check)
    const estaAdicionado = icone.classList.contains("fa-circle-plus");

    if (estaAdicionado) {
        icone.classList.remove("fa-circle-plus");
        icone.classList.add("fa-circle-check", "adicionado");
        icone.title = "Adicionado aos favoritos";
    } else {
        icone.classList.remove("fa-circle-check", "adicionado");
        icone.classList.add("fa-circle-plus");
        icone.title = "Adicionar aos favoritos";
    }
});