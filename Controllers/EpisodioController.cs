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

        private async Task CarregarPodcasts()
        {
            ViewBag.Podcasts = await _context.Podcasts
                .OrderBy(p => p.Nome)
                .ToListAsync();
        }

        private static bool ExtensaoImagemValida(string fileName)
        {
            var extensao = Path.GetExtension(fileName).ToLowerInvariant();
            string[] extensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };
            return extensoesPermitidas.Contains(extensao);
        }

        private static bool ExtensaoAudioValida(string fileName)
        {
            var extensao = Path.GetExtension(fileName).ToLowerInvariant();
            string[] extensoesAudio = { ".mp3", ".wav", ".ogg", ".m4a" };
            return extensoesAudio.Contains(extensao);
        }

        private async Task<string?> SalvarArquivoAsync(IFormFile? arquivo, string subpasta)
        {
            if (arquivo == null || arquivo.Length == 0)
                return null;

            string pastaDestino = Path.Combine(_environment.WebRootPath, "imgs", subpasta);
            Directory.CreateDirectory(pastaDestino);

            string nomeArquivo = $"{Guid.NewGuid()}{Path.GetExtension(arquivo.FileName).ToLowerInvariant()}";
            string caminhoCompleto = Path.Combine(pastaDestino, nomeArquivo);

            await using var stream = new FileStream(caminhoCompleto, FileMode.Create);
            await arquivo.CopyToAsync(stream);

            return $"imgs/{subpasta}/{nomeArquivo}";
        }

        private void RemoverArquivoSeExistir(string? caminhoRelativo)
        {
            if (string.IsNullOrWhiteSpace(caminhoRelativo))
                return;

            var caminhoFisico = Path.Combine(_environment.WebRootPath, caminhoRelativo.TrimStart('/', '\\'));
            if (System.IO.File.Exists(caminhoFisico))
            {
                System.IO.File.Delete(caminhoFisico);
            }
        }

        // ==========================================
        // 1. LISTAGEM (GET: /Episodio)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Index(string? busca, int? podcastId)
        {
            var consulta = _context.Episodios
                .AsNoTracking()
                .Include(e => e.IdPodcast)
                .Where(e => e.Excluido != true);

            if (!string.IsNullOrWhiteSpace(busca))
            {
                consulta = consulta.Where(e =>
                    e.Nome.Contains(busca) ||
                    (e.Categoria != null && e.Categoria.Contains(busca)) ||
                    (e.Descricao != null && e.Descricao.Contains(busca)) ||
                    e.IdPodcast.Any(p => p.Nome.Contains(busca)));
            }

            if (podcastId.HasValue && podcastId.Value > 0)
            {
                consulta = consulta.Where(e => e.IdPodcast.Any(p => p.IdPodcast == podcastId.Value));
            }

            await CarregarPodcasts();

            ViewBag.Busca = busca;
            ViewBag.PodcastId = podcastId;

            var episodios = await consulta
                .OrderByDescending(e => e.IdEpisodio)
                .Select(e => new EpisodioListaViewModel
                {
                    IdEpisodio = e.IdEpisodio,
                    Nome = e.Nome,
                    Podcast = e.IdPodcast.Select(p => p.Nome).FirstOrDefault() ?? "Sem podcast",
                    Categoria = e.Categoria,
                    CaminhoImagem = e.CaminhoImagem,
                    CaminhoAudio = e.CaminhoAudio,
                    DataCriacao = e.DataCriacao
                })
                .ToListAsync();

            return View(episodios);
        }

        // ==========================================
        // 2. CADASTRO (GET: /Episodio/AdicionarEpisodio)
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

        // ==========================================
        // 2. CADASTRO (POST: /Episodio/AdicionarEpisodio)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(104857600)] // 100 MB
        [RequestFormLimits(MultipartBodyLengthLimit = 104857600)]
        public async Task<IActionResult> AdicionarEpisodio(AdicionarEpisodioViewModel model)
        {
            if (model.PodcastId <= 0)
            {
                ModelState.AddModelError(nameof(model.PodcastId), "Selecione um podcast.");
            }
            else
            {
                bool podcastExiste = await _context.Podcasts.AnyAsync(p => p.IdPodcast == model.PodcastId);
                if (!podcastExiste)
                {
                    ModelState.AddModelError(nameof(model.PodcastId), "O podcast selecionado é inválido.");
                }
            }

            if (model.Capa is { Length: > 0 } && !ExtensaoImagemValida(model.Capa.FileName))
            {
                ModelState.AddModelError(nameof(model.Capa), "Formato de imagem inválido. Utilize um arquivo .png, .jpg, .jpeg ou .webp.");
            }

            if (model.Audio == null || model.Audio.Length == 0)
            {
                ModelState.AddModelError(nameof(model.Audio), "O arquivo de áudio do episódio é obrigatório.");
            }
            else if (!ExtensaoAudioValida(model.Audio.FileName))
            {
                ModelState.AddModelError(nameof(model.Audio), "Formato de áudio inválido. Use .mp3, .wav, .ogg ou .m4a.");
            }

            if (!ModelState.IsValid)
            {
                await CarregarPodcasts();
                return View(model);
            }

            string? caminhoCapa = null;
            string? caminhoAudio = null;

            try
            {
                caminhoCapa = await SalvarArquivoAsync(model.Capa, "capas");
                caminhoAudio = await SalvarArquivoAsync(model.Audio, "audios");

                var podcast = await _context.Podcasts.FindAsync(model.PodcastId);

                var episodio = new Episodios
                {
                    Nome = model.Titulo,
                    Descricao = model.Descricao,
                    Categoria = model.Categoria,
                    CaminhoImagem = caminhoCapa,
                    CaminhoAudio = caminhoAudio!,
                    DataCriacao = DateOnly.FromDateTime(DateTime.Now),
                    Excluido = false
                };

                if (podcast != null)
                {
                    episodio.IdPodcast.Add(podcast);
                }

                _context.Episodios.Add(episodio);
                await _context.SaveChangesAsync();

                TempData["Sucesso"] = "Episódio cadastrado com sucesso";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                RemoverArquivoSeExistir(caminhoCapa);
                RemoverArquivoSeExistir(caminhoAudio);

                ModelState.AddModelError(string.Empty, "Erro ao salvar o episódio. Tente novamente.");
                await CarregarPodcasts();
                return View(model);
            }
        }

        // ==========================================
        // 3. EDITAR (GET: /Episodio/Editar/5)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var episodio = await _context.Episodios
                .Include(e => e.IdPodcast)
                .FirstOrDefaultAsync(e => e.IdEpisodio == id && e.Excluido != true);

            if (episodio == null)
                return NotFound();

            var vm = new EditarEpisodioViewModel
            {
                IdEpisodio = episodio.IdEpisodio,
                Titulo = episodio.Nome,
                Descricao = episodio.Descricao ?? string.Empty,
                Categoria = episodio.Categoria,
                CaminhoCapaAtual = episodio.CaminhoImagem,
                CaminhoAudioAtual = episodio.CaminhoAudio,
                PodcastId = episodio.IdPodcast.FirstOrDefault()?.IdPodcast ?? 0
            };

            await CarregarPodcasts();
            return View(vm);
        }

        // ==========================================
        // 3. EDITAR (POST: /Episodio/Editar)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(104857600)] // 100 MB
        [RequestFormLimits(MultipartBodyLengthLimit = 104857600)]
        public async Task<IActionResult> Editar(EditarEpisodioViewModel model)
        {
            var episodio = await _context.Episodios
                .Include(e => e.IdPodcast)
                .FirstOrDefaultAsync(e => e.IdEpisodio == model.IdEpisodio && e.Excluido != true);

            if (episodio == null)
                return NotFound();

            if (model.PodcastId <= 0)
            {
                ModelState.AddModelError(nameof(model.PodcastId), "Selecione um podcast.");
            }
            else
            {
                bool podcastExiste = await _context.Podcasts.AnyAsync(p => p.IdPodcast == model.PodcastId);
                if (!podcastExiste)
                {
                    ModelState.AddModelError(nameof(model.PodcastId), "O podcast selecionado é inválido.");
                }
            }

            if (model.Capa is { Length: > 0 } && !ExtensaoImagemValida(model.Capa.FileName))
            {
                ModelState.AddModelError(nameof(model.Capa), "Formato de imagem inválido. Utilize um arquivo .png, .jpg, .jpeg ou .webp.");
            }

            if (model.Audio is { Length: > 0 } && !ExtensaoAudioValida(model.Audio.FileName))
            {
                ModelState.AddModelError(nameof(model.Audio), "Formato de áudio inválido. Use .mp3, .wav, .ogg ou .m4a.");
            }

            if (!ModelState.IsValid)
            {
                await CarregarPodcasts();
                return View(model);
            }

            string? novaCapa = null;
            string? novoAudio = null;

            try
            {
                if (model.Capa is { Length: > 0 })
                {
                    novaCapa = await SalvarArquivoAsync(model.Capa, "capas");
                    RemoverArquivoSeExistir(episodio.CaminhoImagem);
                    episodio.CaminhoImagem = novaCapa;
                }

                if (model.Audio is { Length: > 0 })
                {
                    novoAudio = await SalvarArquivoAsync(model.Audio, "audios");
                    RemoverArquivoSeExistir(episodio.CaminhoAudio);
                    episodio.CaminhoAudio = novoAudio!;
                }

                episodio.Nome = model.Titulo;
                episodio.Descricao = model.Descricao;
                episodio.Categoria = model.Categoria;

                episodio.IdPodcast.Clear();
                var podcast = await _context.Podcasts.FindAsync(model.PodcastId);
                if (podcast != null)
                {
                    episodio.IdPodcast.Add(podcast);
                }

                await _context.SaveChangesAsync();

                TempData["Sucesso"] = "Episódio atualizado com sucesso";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                RemoverArquivoSeExistir(novaCapa);
                RemoverArquivoSeExistir(novoAudio);

                ModelState.AddModelError(string.Empty, "Erro ao atualizar o episódio. Tente novamente.");
                await CarregarPodcasts();
                return View(model);
            }
        }

        // ==========================================
        // 4. EXCLUIR (POST: /Episodio/Excluir/5)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id)
        {
            var episodio = await _context.Episodios.FindAsync(id);
            if (episodio != null)
            {
                episodio.Excluido = true;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}