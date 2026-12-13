//
var audio = new Audio();
var ListaExecucao = [];
var PosExecucao = 0;
var TipoAtual;
let Pausado = true;
const iconePausa = document.getElementById("icone-pause");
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
  inpPorcentagem.value = (audio.currentTime / audio.duration) * 100;
})

botaoEsconder.addEventListener("click", function () {
    aside.classList.add("oculto");
    botaoMostrar.classList.remove("oculto");
})

botaoMostrar.addEventListener("click", function () {
    botaoMostrar.classList.add("oculto");
    aside.classList.remove("oculto");
})

async function AlternarOculto(_id, _tipo) {
    ListaExecucao.push(_id);
    PosExecucao = ListaExecucao.length -1;
    botaoMostrar.classList.add("oculto");
    aside.classList.remove("oculto");

    MudarCapaPlayer(_id, _tipo);
}

async function MudarCapaPlayer(_id, _tipo) {
    let data = await GetMediaInfo(_id, _tipo);

    TipoAtual = _tipo;

    console.log(data);

    capaPlayer.setAttribute("src", data.caminhoImagem);
  AtualizarLetras(_id, _tipo);
  AtualizarInfoPlayer(_id, _tipo);
  CarregarMusica(_id);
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

function CarregarMusica(_id) {
  console.log(`/audio/${_id}.mp3`);
  audio.src = `/audio/21.mp3`;
  audio.play();
  Pausado = false;
}

//CONTROLE MIDIA

async function AdicionarLista(_id, _tipo) {
    let data = await GetMediaInfo(_id, _tipo);
    ListaExecucao.push(data.id);
    console.log(ListaExecucao);
}

async function Avancar() {
    if (PosExecucao + 1 <= ListaExecucao.length - 1) {
        PosExecucao++;
        console.log(PosExecucao);
        await MudarCapaPlayer(ListaExecucao[PosExecucao], TipoAtual);
    }
}
async function Retardar() {
    if (PosExecucao - 1 >= 0) {
        PosExecucao--;
        console.log(PosExecucao);
        await MudarCapaPlayer(ListaExecucao[PosExecucao], TipoAtual);
    }

}

function PausarRetomar() {
  const botao = document.getElementById("botao-pausar");
  // Busca a tag <img> dentro do botão (ou usa a variável global iconePausa, se preferir)
  const icone = botao?.querySelector("img") || iconePausa;

  if (!Pausado) {
    audio.pause();
    Pausado = true;
    if (icone) icone.src = "/imgs/Imagens/Icone_play.svg"; // <-- Ajuste o nome do arquivo de play se for diferente
    if (botao) botao.setAttribute("aria-label", "Retomar música");
  } else {
    audio.play().then(() => {
      Pausado = false;
      if (icone) icone.src = "/imgs/Imagens/Icone_pausa.svg";
      if (botao) botao.setAttribute("aria-label", "Pausar música");
    }).catch(() => {
      Pausado = true;
    });
  }

  botao?.classList.remove("animacao-pausa");
  if (botao) {
    void botao.offsetWidth;
    botao.classList.add("animacao-pausa");
  }
}

function PorcentagemSom() {
  porcento = inpPorcentagem.value;
  console.log(porcento);
  audio.currentTime = (porcento / 100) * audio.duration;
}

// LETRAS

async function AtualizarLetras(_id, _tipo) {
    const request = await fetch(`/letras/${_id}.txt`);
    const file = await request.text();
    console.log(request);
    console.log(file);
    if (_tipo == "Musica") {
        campoLetras.innerHTML = file;
    }
}

async function AtualizarInfoPlayer(_id, _tipo){
  let data = await GetMediaInfo(_id, _tipo);
  campoNomeAutor.innerHTML = data.autor;
  campoNomeMusica.innerHTML = data.nome;
}
