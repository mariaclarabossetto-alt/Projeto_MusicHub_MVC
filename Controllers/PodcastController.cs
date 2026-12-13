using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHub.Data;
using Projeto_MusicHub.Models;
using Projeto_MusicHub_MVC.ViewModels;

namespace Projeto_MusicHub_MVC.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class PodcastController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public PodcastController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // ==========================================
        // 1. LISTAGEM (INDEX)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Index(string? busca)
        {
            var consulta = _context.Podcasts
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(busca))
            {
                consulta = consulta.Where(p =>
                    p.Nome.Contains(busca) ||
                    (p.Descricao != null && p.Descricao.Contains(busca))
                );
            }

            ViewBag.Busca = busca;

            var podcasts = await consulta
                .OrderBy(p => p.Nome)
                .ToListAsync();

            return View(podcasts);
        }

        // ==========================================
        // 2. CADASTRO (GET e POST)
        // ==========================================
        [HttpGet]
        public IActionResult AdicionarPodcast()
        {
            var viewModel = new AdicionarPodcastViewModel();
            return View(viewModel);
        }


        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var podcast = await _context.Podcasts.FindAsync(id);
            if (podcast == null) return NotFound();
            return View("AdicionarPodcast", new AdicionarPodcastViewModel {
                IdPodcast = podcast.IdPodcast, Nome = podcast.Nome,
                Descricao = podcast.Descricao, CaminhoImagemAtual = podcast.CaminhoImagem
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
        public async Task<IActionResult> AdicionarPodcast(AdicionarPodcastViewModel model)
        {
            // Verifica a extensão da imagem da capa
            if (model.Capa != null && model.Capa.Length > 0)
            {
                var extensao = Path.GetExtension(model.Capa.FileName).ToLower();
                string[] extensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };

                if (!extensoesPermitidas.Contains(extensao))
                {
                    ModelState.AddModelError("Capa", "Formato de imagem inválido. Utilize um arquivo .png, .jpg, .jpeg ou .webp");
                }
            }

            // Verifica a extensão do áudio (caso tenha sido enviado na criação do podcast)
            if (model.Audio != null && model.Audio.Length > 0)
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
                return View("AdicionarPodcast", model);
            }

            string? caminhoCapa = await SalvarArquivoAsync(model.Capa, "podcasts");
            string? caminhoAudio = await SalvarArquivoAsync(model.Audio, "audios");

            Podcasts podcast;
            if (model.IdPodcast > 0)
            {
                podcast = await _context.Podcasts.FindAsync(model.IdPodcast);
                if (podcast == null) return NotFound();
            }
            else
            {
                podcast = new Podcasts { DataCriacao = DateOnly.FromDateTime(DateTime.Now) };
                _context.Podcasts.Add(podcast);
            }
            podcast.Nome = model.Nome;
            podcast.Descricao = model.Descricao;
            if (caminhoCapa != null) podcast.CaminhoImagem = caminhoCapa;

            // Se um áudio inicial foi anexado, já cria e vincula o primeiro episódio ao podcast
            if (model.IdPodcast == 0 && !string.IsNullOrEmpty(caminhoAudio))
            {
                var episodioInicial = new Episodios
                {
                    Nome = model.Episodio.HasValue ? $"Episódio {model.Episodio.Value}" : model.Nome,
                    Descricao = model.Descricao,
                    Categoria = model.Categoria,
                    CaminhoImagem = caminhoCapa,
                    CaminhoAudio = caminhoAudio,
                    Numero = model.Episodio ?? 1,
                    Temporada = model.Temporada,
                    DataCriacao = DateOnly.FromDateTime(DateTime.Now),
                    Excluido = false
                };

                episodioInicial.IdPodcast.Add(podcast);
                _context.Episodios.Add(episodioInicial);
            }

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = model.IdPodcast > 0 ? "Podcast atualizado com sucesso" : "Podcast cadastrado com sucesso";

            return RedirectToAction("Index");
        }
    }
}