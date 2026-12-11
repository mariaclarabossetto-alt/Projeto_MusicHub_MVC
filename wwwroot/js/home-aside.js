// CONTROLE DO PLAYER LATERAL
const botaoEsconder = document.getElementById("botao-minimizar");
const aside = document.getElementById("player");
const botaoMostrar = document.getElementById("botao-mostrar");

const audioPlayer = document.getElementById("audio-player-lateral");
const playerCapa = document.getElementById("player-capa");
const playerTitulo = document.getElementById("player-titulo");
const playerAutor = document.getElementById("player-autor");
const playerDescricao = document.getElementById("player-descricao");
const playerProgresso = document.getElementById("player-progresso");
const playerTempoAtual = document.getElementById("player-tempo-atual");
const playerTempoTotal = document.getElementById("player-tempo-total");
const playerBtnPlay = document.getElementById("player-btn-play");
const playerBtnDownload = document.getElementById("player-btn-download");
const playerBtnLink = document.getElementById("player-btn-link");

const CAPA_PADRAO = "/imgs/capas/aceofspades.webp";

let filaFaixas = [];
let indiceFaixaAtual = 0;

botaoEsconder?.addEventListener("click", function () {
    aside.classList.add("oculto");
    botaoMostrar.classList.remove("oculto");
});

botaoMostrar?.addEventListener("click", function () {
    botaoMostrar.classList.add("oculto");
    aside.classList.remove("oculto");
});

function formatarTempoPlayer(segundos) {
    if (!isFinite(segundos) || isNaN(segundos) || segundos < 0) return "0:00";
    const min = Math.floor(segundos / 60);
    const seg = Math.floor(segundos % 60);
    return `${min}:${seg.toString().padStart(2, "0")}`;
}

function atualizarIconePlayPause(tocando) {
    if (!playerBtnPlay) return;
    playerBtnPlay.classList.remove("fa-circle-play", "fa-circle-pause");
    playerBtnPlay.classList.add(tocando ? "fa-circle-pause" : "fa-circle-play");
}

function carregarFaixa(indice, autoPlay = true) {
    if (!filaFaixas || filaFaixas.length === 0) return;

    indiceFaixaAtual = indice;
    const faixa = filaFaixas[indiceFaixaAtual];

    playerCapa.src = faixa.caminhoImagem || CAPA_PADRAO;
    playerTitulo.textContent = faixa.nome || "Sem título";
    playerAutor.textContent = faixa.autor || "";
    playerDescricao.textContent = faixa.descricao || "";

    playerProgresso.value = 0;
    playerTempoAtual.textContent = "0:00";
    playerTempoTotal.textContent = "0:00";

    if (faixa.caminhoAudio) {
        audioPlayer.src = faixa.caminhoAudio;
        playerBtnDownload.href = faixa.caminhoAudio;
        playerBtnDownload.style.pointerEvents = "auto";
        playerBtnDownload.style.opacity = "1";

        if (autoPlay) {
            audioPlayer.play()
                .then(() => atualizarIconePlayPause(true))
                .catch(() => atualizarIconePlayPause(false));
        }
    } else {
        audioPlayer.pause();
        audioPlayer.removeAttribute("src");
        playerBtnDownload.removeAttribute("href");
        playerBtnDownload.style.pointerEvents = "none";
        playerBtnDownload.style.opacity = "0.4";
        atualizarIconePlayPause(false);
        playerDescricao.textContent = (faixa.descricao ? faixa.descricao + "\n\n" : "") + "Arquivo de áudio não disponível para esta mídia.";
    }
}

async function AlternarOculto(_id, _tipo) {
    botaoMostrar.classList.add("oculto");
    aside.classList.remove("oculto");

    try {
        const request = await fetch("/Home/GetMediaInfo", {
            method: "POST",
            headers: {
                "Content-Type": "application/x-www-form-urlencoded"
            },
            body: new URLSearchParams({
                id: _id,
                tipo: _tipo
            })
        });

        const data = await request.json();
        if (!data || !data.sucesso) return;

        if (data.faixas && data.faixas.length > 0) {
            filaFaixas = data.faixas;
            carregarFaixa(0, true);
        } else {
            filaFaixas = [];
            indiceFaixaAtual = 0;
            audioPlayer.pause();
            audioPlayer.removeAttribute("src");
            atualizarIconePlayPause(false);

            playerCapa.src = data.caminhoImagem || CAPA_PADRAO;
            playerTitulo.textContent = data.nome || "Sem título";
            playerAutor.textContent = data.autor || "";
            playerDescricao.textContent = data.descricao || "Nenhuma faixa disponível.";
            playerProgresso.value = 0;
            playerTempoAtual.textContent = "0:00";
            playerTempoTotal.textContent = "0:00";
        }
    } catch (erro) {
        console.error("Erro ao carregar mídia no player:", erro);
    }
}

function playpause() {
    if (!audioPlayer.src) return;

    if (audioPlayer.paused) {
        audioPlayer.play()
            .then(() => atualizarIconePlayPause(true))
            .catch(err => console.error(err));
    } else {
        audioPlayer.pause();
        atualizarIconePlayPause(false);
    }
}

function retardar() {
    if (!audioPlayer.src) return;

    // Se houver faixa anterior no álbum e estiver nos primeiros 3s, volta de faixa; senão retrocede 10s
    if (filaFaixas.length > 1 && indiceFaixaAtual > 0 && audioPlayer.currentTime <= 3) {
        carregarFaixa(indiceFaixaAtual - 1, true);
    } else {
        audioPlayer.currentTime = Math.max(0, audioPlayer.currentTime - 10);
    }
}

function avancar() {
    if (!audioPlayer.src) return;

    // Se houver próxima faixa no álbum, avança para ela; senão avança 10s no áudio atual
    if (filaFaixas.length > 1 && indiceFaixaAtual < filaFaixas.length - 1) {
        carregarFaixa(indiceFaixaAtual + 1, true);
    } else if (isFinite(audioPlayer.duration)) {
        audioPlayer.currentTime = Math.min(audioPlayer.duration, audioPlayer.currentTime + 10);
    }
}

// Eventos nativos do <audio>
audioPlayer?.addEventListener("loadedmetadata", () => {
    playerTempoTotal.textContent = formatarTempoPlayer(audioPlayer.duration);
});

audioPlayer?.addEventListener("timeupdate", () => {
    playerTempoAtual.textContent = formatarTempoPlayer(audioPlayer.currentTime);
    if (isFinite(audioPlayer.duration) && audioPlayer.duration > 0) {
        playerProgresso.value = (audioPlayer.currentTime / audioPlayer.duration) * 100;
    }
});

audioPlayer?.addEventListener("play", () => atualizarIconePlayPause(true));
audioPlayer?.addEventListener("pause", () => atualizarIconePlayPause(false));

audioPlayer?.addEventListener("ended", () => {
    // Toca automaticamente a próxima faixa do álbum se houver
    if (filaFaixas.length > 1 && indiceFaixaAtual < filaFaixas.length - 1) {
        carregarFaixa(indiceFaixaAtual + 1, true);
    } else {
        atualizarIconePlayPause(false);
        playerProgresso.value = 0;
    }
});

// Arrastar a barra de progresso para mudar o tempo da música/podcast
playerProgresso?.addEventListener("input", (e) => {
    if (!isFinite(audioPlayer.duration) || audioPlayer.duration <= 0) return;
    const pct = parseFloat(e.target.value);
    audioPlayer.currentTime = (pct / 100) * audioPlayer.duration;
});

// Copiar link direto do áudio
playerBtnLink?.addEventListener("click", () => {
    if (audioPlayer.src) {
        navigator.clipboard?.writeText(audioPlayer.src);
    }
});