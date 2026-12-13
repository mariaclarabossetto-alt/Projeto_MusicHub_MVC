using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHub.Data;
using Projeto_MusicHub.Models;
using Projeto_MusicHub_MVC.ViewModels;

namespace Projeto_MusicHub_MVC.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class EpisodioController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public EpisodioController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // Carrega apenas os Podcasts para preencher o <select> na View
        private async Task CarregarPodcasts()
        {
            ViewBag.Podcasts = await _context.Podcasts
                .OrderBy(p => p.Nome) // Ajuste para p.Nome se a propriedade se chamar Nome
                .ToListAsync();
        }

        // ==========================================
        // 1. LISTAGEM (INDEX)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Index(string? busca, int? podcastId)
        {
            var consulta = _context.Episodios
                .Include(e => e.IdPodcast)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(busca))
            {
                consulta = consulta.Where(e =>
                    e.Nome.Contains(busca) ||
                    (e.Descricao != null && e.Descricao.Contains(busca))
                );
            }

            if (podcastId.HasValue)
            {
                // Como IdPodcast é ICollection<Podcasts>, usamos .Any()
                consulta = consulta.Where(e => e.IdPodcast.Any(p => p.IdPodcast == podcastId.Value));
            }

            await CarregarPodcasts();

            ViewBag.Busca = busca;
            ViewBag.PodcastId = podcastId;

            var episodios = await consulta
                .OrderBy(e => e.Nome) // Troque para a propriedade de data se existir no seu Model
                .ToListAsync();

            return View(episodios);
        }

        // ==========================================
        // 2. CADASTRO (GET e POST)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> AdicionarEpisodio(int? podcastId)
        {
            await CarregarPodcasts();

            var viewModel = new AdicionarEpisodioViewModel
            {
                PodcastId = podcastId ?? 0
            };

            return View(viewModel);
        }


        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var episodio = await _context.Episodios.Include(e => e.IdPodcast).FirstOrDefaultAsync(e => e.IdEpisodio == id);
            if (episodio == null) return NotFound();
            await CarregarPodcasts();
            return View("AdicionarEpisodio", new AdicionarEpisodioViewModel {
                IdEpisodio = episodio.IdEpisodio, Titulo = episodio.Nome,
                Descricao = episodio.Descricao ?? string.Empty, Categoria = episodio.Categoria,
                PodcastId = episodio.IdPodcast.Select(p => p.IdPodcast).FirstOrDefault(),
                CaminhoAudioAtual = episodio.CaminhoAudio, CaminhoCapaAtual = episodio.CaminhoImagem
            });
        }

        private async Task<string?> SalvarArquivoAsync(IFormFile? arquivo, string subpasta)
        {
            if (arquivo == null || arquivo.Length == 0)
                return null;

            string pastaDestino = Path.Combine(_environment.WebRootPath, "imgs", subpasta);
            Directory.CreateDirectory(pastaDestino);

            string nomeArquivo = $"{Guid.NewGuid()}{Path.GetExtension(arquivo.FileName).ToLower()}";
            string caminhoCompleto = Path.Combine(pastaDestino, nomeArquivo);

            using (var stream = new FileStream(caminhoCompleto, FileMode.Create))
            {
                await arquivo.CopyToAsync(stream);
            }

            return $"imgs/{subpasta}/{nomeArquivo}";
        }

        [HttpPost]
        [RequestSizeLimit(104857600)] // 100 MB
        [RequestFormLimits(MultipartBodyLengthLimit = 104857600)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdicionarEpisodio(AdicionarEpisodioViewModel model)
        {
            // Valida se o Podcast selecionado existe
            if (model.PodcastId <= 0)
            {
                ModelState.AddModelError("PodcastId", "Selecione um podcast.");
            }
            else
            {
                bool podcastExiste = await _context.Podcasts.AnyAsync(p => p.IdPodcast == model.PodcastId);
                if (!podcastExiste)
                {
                    ModelState.AddModelError("PodcastId", "O podcast selecionado é inválido.");
                }
            }

            // verifica a extensão da imagem
            if (model.Capa != null && model.Capa.Length > 0)
            {
                // obtém a extensão do arquivo e converte para letras minúsculas
                var extensao = Path.GetExtension(model.Capa.FileName).ToLower();

                string[] extensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };

                // Verifica se a extensão do arquivo está entre as permitidas
                // Contains(extensao) -> verifica se determinado valor está dentro do array e retorna true ou false
                if (!extensoesPermitidas.Contains(extensao))
                {
                    ModelState.AddModelError("Capa", "Formato de imagem inválido. Utilize um arquivo .png, .jpg, .jpeg ou .webp");
                }
            }

            // Valida obrigatoriedade e extensão do Áudio
            if (model.IdEpisodio == 0 && (model.Audio == null || model.Audio.Length == 0))
            {
                ModelState.AddModelError("Audio", "O arquivo de áudio do episódio é obrigatório.");
            }
            else if (model.Audio != null && model.Audio.Length > 0)
            {
                var extAudio = Path.GetExtension(model.Audio.FileName).ToLower();
                string[] extensoesAudio = { ".mp3", ".wav", ".ogg", ".m4a" };

                if (!extensoesAudio.Contains(extAudio))
                {
                    ModelState.AddModelError("Audio", "Formato de áudio inválido. Use .mp3, .wav, .ogg ou .m4a.");
                }
            }

            if (!ModelState.IsValid)
            {
                await CarregarPodcasts();
                return View("AdicionarEpisodio", model);
            }

            string? caminhoCapa = await SalvarArquivoAsync(model.Capa, "capas");
            string? caminhoAudio = await SalvarArquivoAsync(model.Audio, "audios");

            var podcast = await _context.Podcasts.FindAsync(model.PodcastId);
            Episodios episodio;
            if (model.IdEpisodio > 0)
            {
                episodio = await _context.Episodios.Include(e => e.IdPodcast).FirstOrDefaultAsync(e => e.IdEpisodio == model.IdEpisodio);
                if (episodio == null) return NotFound();
                episodio.IdPodcast.Clear();
            }
            else
            {
                episodio = new Episodios { DataCriacao = DateOnly.FromDateTime(DateTime.Now), Excluido = false };
                _context.Episodios.Add(episodio);
            }
            episodio.Nome = model.Titulo;
            episodio.Descricao = model.Descricao;
            episodio.Categoria = model.Categoria;
            if (caminhoCapa != null) episodio.CaminhoImagem = caminhoCapa;
            if (caminhoAudio != null) episodio.CaminhoAudio = caminhoAudio;

            if (podcast != null)
            {
                episodio.IdPodcast.Add(podcast);
            }

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = model.IdEpisodio > 0 ? "Episódio atualizado com sucesso" : "Episódio cadastrado com sucesso";


            return RedirectToAction("Index", new { podcastId = model.PodcastId });
        }
    }
}