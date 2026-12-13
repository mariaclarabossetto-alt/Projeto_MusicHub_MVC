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
        // 1. LISTAGEM (GET: /Podcast)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Index(string? busca)
        {
            var consulta = _context.Podcasts
                .AsNoTracking()
                .Include(p => p.IdEpisodio)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(busca))
            {
                consulta = consulta.Where(p =>
                    p.Nome.Contains(busca) ||
                    (p.Descricao != null && p.Descricao.Contains(busca)));
            }

            ViewBag.Busca = busca;

            var podcasts = await consulta
                .OrderByDescending(p => p.IdPodcast)
                .Select(p => new PodcastListaViewModel
                {
                    IdPodcast = p.IdPodcast,
                    Nome = p.Nome,
                    Descricao = p.Descricao,
                    CaminhoImagem = p.CaminhoImagem,
                    DataCriacao = p.DataCriacao,
                    QuantidadeEpisodios = p.IdEpisodio.Count(e => e.Excluido != true)
                })
                .ToListAsync();

            return View(podcasts);
        }

        // ==========================================
        // 2. CADASTRO (GET: /Podcast/AdicionarPodcast)
        // ==========================================
        [HttpGet]
        public IActionResult AdicionarPodcast()
        {
            return View(new AdicionarPodcastViewModel());
        }

        // ==========================================
        // 2. CADASTRO (POST: /Podcast/AdicionarPodcast)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(104857600)] // 100 MB
        [RequestFormLimits(MultipartBodyLengthLimit = 104857600)]
        public async Task<IActionResult> AdicionarPodcast(AdicionarPodcastViewModel model)
        {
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
                return View(model);
            }

            string? caminhoCapa = null;
            string? caminhoAudio = null;

            try
            {
                caminhoCapa = await SalvarArquivoAsync(model.Capa, "podcasts");
                caminhoAudio = await SalvarArquivoAsync(model.Audio, "audios");

                var podcast = new Podcasts
                {
                    Nome = model.Nome,
                    Descricao = model.Descricao,
                    CaminhoImagem = caminhoCapa,
                    DataCriacao = DateOnly.FromDateTime(DateTime.Now)
                };

                // Se um áudio inicial foi anexado, já cria e vincula o primeiro episódio ao podcast
                if (!string.IsNullOrEmpty(caminhoAudio))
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

                _context.Podcasts.Add(podcast);
                await _context.SaveChangesAsync();

                TempData["Sucesso"] = "Podcast cadastrado com sucesso";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                RemoverArquivoSeExistir(caminhoCapa);
                RemoverArquivoSeExistir(caminhoAudio);

                ModelState.AddModelError(string.Empty, "Erro ao salvar o podcast. Tente novamente.");
                return View(model);
            }
        }

        // ==========================================
        // 3. EDITAR (GET: /Podcast/Editar/5)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var podcast = await _context.Podcasts
                .FirstOrDefaultAsync(p => p.IdPodcast == id);

            if (podcast == null)
                return NotFound();

            var vm = new EditarPodcastViewModel
            {
                IdPodcast = podcast.IdPodcast,
                Nome = podcast.Nome,
                Descricao = podcast.Descricao,
                CaminhoCapaAtual = podcast.CaminhoImagem
            };

            return View(vm);
        }

        // ==========================================
        // 3. EDITAR (POST: /Podcast/Editar)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(EditarPodcastViewModel model)
        {
            var podcast = await _context.Podcasts
                .FirstOrDefaultAsync(p => p.IdPodcast == model.IdPodcast);

            if (podcast == null)
                return NotFound();

            if (model.Capa is { Length: > 0 } && !ExtensaoImagemValida(model.Capa.FileName))
            {
                ModelState.AddModelError(nameof(model.Capa), "Formato de imagem inválido. Utilize um arquivo .png, .jpg, .jpeg ou .webp.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string? novaCapa = null;

            try
            {
                if (model.Capa is { Length: > 0 })
                {
                    novaCapa = await SalvarArquivoAsync(model.Capa, "podcasts");
                    RemoverArquivoSeExistir(podcast.CaminhoImagem);
                    podcast.CaminhoImagem = novaCapa;
                }

                podcast.Nome = model.Nome;
                podcast.Descricao = model.Descricao;

                await _context.SaveChangesAsync();

                TempData["Sucesso"] = "Podcast atualizado com sucesso";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                RemoverArquivoSeExistir(novaCapa);

                ModelState.AddModelError(string.Empty, "Erro ao atualizar o podcast. Tente novamente.");
                return View(model);
            }
        }

        // ==========================================
        // 4. EXCLUIR (POST: /Podcast/Excluir/5)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id)
        {
            var podcast = await _context.Podcasts
                .Include(p => p.IdEpisodio)
                .FirstOrDefaultAsync(p => p.IdPodcast == id);

            if (podcast != null)
            {
                if (podcast.IdEpisodio.Any(e => e.Excluido != true))
                {
                    TempData["Erro"] = "Não é possível excluir um podcast que possui episódios ativos vinculados.";
                    return RedirectToAction(nameof(Index));
                }

                podcast.IdEpisodio.Clear();
                RemoverArquivoSeExistir(podcast.CaminhoImagem);

                _context.Podcasts.Remove(podcast);
                await _context.SaveChangesAsync();

                TempData["Sucesso"] = "Podcast excluído com sucesso";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}