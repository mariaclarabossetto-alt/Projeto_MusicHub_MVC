//
var audio = new Audio();
var ListaExecucao = [];
var TiposExecucao = [];
var PosExecucao = 0;
var TipoAtual;
let Pausado = true;
let musicaAtualId = null;
// CONTROLE VISUALIDADE

botaoEsconder = document.getElementById("botao-minimizar");
aside = document.getElementById("player");
botaoMostrar = document.getElementById("botao-mostrar");

capaPlayer = document.getElementById("capa-player");
campoLetras = document.getElementById("campo-letras");

campoNomeAutor = document.getElementById("titulo-autor");
campoNomeMusica = document.getElementById("titulo-musica");

inpPorcentagem = document.getElementById("inpPorcento");

audio.addEventListener('timeupdate', () => {
  if (inpPorcentagem && Number.isFinite(audio.duration) && audio.duration > 0) inpPorcentagem.value = (audio.currentTime / audio.duration) * 100;
});

botaoEsconder?.addEventListener("click", function () {
    aside.classList.add("oculto");
    botaoMostrar.classList.remove("oculto");
})

botaoMostrar?.addEventListener("click", function () {
    botaoMostrar.classList.add("oculto");
    aside.classList.remove("oculto");
})

async function AlternarOculto(_id, _tipo) {
    ListaExecucao.push(_id);
    TiposExecucao.push(_tipo);
    PosExecucao = ListaExecucao.length - 1;
    botaoMostrar.classList.add("oculto");
    aside.classList.remove("oculto");

    await MudarCapaPlayer(_id, _tipo);
}

async function MudarCapaPlayer(_id, _tipo) {
    let data = await GetMediaInfo(_id, _tipo);

    TipoAtual = _tipo;
    musicaAtualId = _id;

    console.log(data);

    capaPlayer.setAttribute("src", data.caminhoImagem);
  AtualizarLetras(_id, _tipo);
  AtualizarInfoPlayer(_id, _tipo);
  CarregarMusica(data.caminhoAudio);
}

async function GetMediaInfo(_id, _tipo) {

    const response = await fetch("/home/GetMediaInfo", {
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

    return await response.json()
}

function CarregarMusica(caminhoAudio) {
  if (!caminhoAudio) {
    Pausado = true;
    return;
  }
  const caminho = caminhoAudio.startsWith("/") ? caminhoAudio : `/${caminhoAudio}`;
  const url = new URL(caminho, window.location.origin).href;
  if (audio.src !== url) { audio.src = url; audio.load(); }
  audio.play().then(() => { Pausado = false; }).catch(() => { Pausado = true; });
}

//CONTROLE MIDIA

async function AdicionarLista(_id, _tipo, botao) {
    if (!_id || !_tipo) return;
    let data = await GetMediaInfo(_id, _tipo);
    ListaExecucao.push(_id);
    TiposExecucao.push(_tipo);
    if (botao) {
        botao.classList.remove("animacao-salvo");
        void botao.offsetWidth;
        botao.classList.add("animacao-salvo");
        const icone = botao.querySelector("i");
        if (icone) {
            icone.classList.remove("fa-circle-plus");
            icone.classList.add("fa-check");
            setTimeout(() => {
                icone.classList.remove("fa-check");
                icone.classList.add("fa-circle-plus");
            }, 1100);
        }
        setTimeout(() => botao.classList.remove("animacao-salvo"), 900);
    }
}

async function Avancar() {
    if (PosExecucao + 1 <= ListaExecucao.length - 1) {
        PosExecucao++;
        console.log(PosExecucao);
        await MudarCapaPlayer(ListaExecucao[PosExecucao], TiposExecucao[PosExecucao] || TipoAtual);
    }
}
async function Retardar() {
    if (PosExecucao - 1 >= 0) {
        PosExecucao--;
        console.log(PosExecucao);
        await MudarCapaPlayer(ListaExecucao[PosExecucao], TiposExecucao[PosExecucao] || TipoAtual);
    }

}

function PausarRetomar() {
  const botao = document.getElementById("botao-pausar");
  const icone = botao?.querySelector("i");
  if (!Pausado) {
    audio.pause();
    Pausado = true;
    if (icone) { icone.classList.remove("fa-pause"); icone.classList.add("fa-play"); }
    if (botao) botao.setAttribute("aria-label", "Retomar música");
  } else {
    audio.play().then(() => {
      Pausado = false;
      if (icone) { icone.classList.remove("fa-play"); icone.classList.add("fa-pause"); }
      if (botao) botao.setAttribute("aria-label", "Pausar música");
    }).catch(() => { Pausado = true; });
  }
  botao?.classList.remove("animacao-pausa");
  if (botao) { void botao.offsetWidth; botao.classList.add("animacao-pausa"); }
}

function PorcentagemSom() {
  porcento = inpPorcentagem.value;
  console.log(porcento);
  if (Number.isFinite(audio.duration)) audio.currentTime = (porcento / 100) * audio.duration;
}

// LETRAS

async function AtualizarLetras(_id, _tipo) {
    if (!campoLetras) return;
    if (_tipo !== "Musica") {
        campoLetras.textContent = "Letras não disponíveis para este conteúdo.";
        return;
    }
    try {
        const request = await fetch(`/letras/${_id}.txt`);
        if (!request.ok) throw new Error("Arquivo de letra não encontrado.");
        campoLetras.textContent = await request.text();
    } catch {
        campoLetras.textContent = "Letra não disponível.";
    }
}

async function AtualizarInfoPlayer(_id, _tipo){
  let data = await GetMediaInfo(_id, _tipo);
  campoNomeAutor.innerHTML = data.autor;
  campoNomeMusica.innerHTML = data.nome;
}


// Mantém o ícone sincronizado quando o áudio termina ou é pausado por outra ação.
audio.addEventListener("pause", () => {
    const botao = document.getElementById("botao-pausar");
    const icone = botao?.querySelector("i");
    if (icone) { icone.classList.remove("fa-pause"); icone.classList.add("fa-play"); }
    if (botao) botao.setAttribute("aria-label", "Retomar música");
});
audio.addEventListener("play", () => {
    const botao = document.getElementById("botao-pausar");
    const icone = botao?.querySelector("i");
    if (icone) { icone.classList.remove("fa-play"); icone.classList.add("fa-pause"); }
    if (botao) botao.setAttribute("aria-label", "Pausar música");
});
