using Microsoft.AspNetCore.Mvc;
using Projeto_MusicHub.Data;
using Projeto_MusicHub_MVC.ViewModels;

namespace Projeto_MusicHub_MVC.Controllers
{
    // [Authorize(Roles = "Administrador")]
    public class EpisodioController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public EpisodioController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public IActionResult AdicionarEpisodio(string? podcastId)
        {
            var viewModel = new AdicionarEpisodioViewModel
            {
                PodcastId = podcastId
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> AdicionarEpisodio(AdicionarEpisodioViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string? caminhoCapa = await SalvarArquivoAsync(model.Capa, "capas");
            string? caminhoAudio = await SalvarArquivoAsync(model.Audio, "audios");

            // Próximo passo: instanciar a entidade Episodios e salvar no _context
            // _context.Episodios.Add(...);
            // await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Home");
        }

        private async Task<string?> SalvarArquivoAsync(IFormFile? arquivo, string subpasta)
        {
            if (arquivo == null || arquivo.Length == 0)
                return null;

            string pastaDestino = Path.Combine(_environment.WebRootPath, "uploads", subpasta);
            Directory.CreateDirectory(pastaDestino);

            string nomeArquivo = $"{Guid.NewGuid()}{Path.GetExtension(arquivo.FileName)}";
            string caminhoCompleto = Path.Combine(pastaDestino, nomeArquivo);

            using (var stream = new FileStream(caminhoCompleto, FileMode.Create))
            {
                await arquivo.CopyToAsync(stream);
            }

            return $"/uploads/{subpasta}/{nomeArquivo}";
        }
    }
}