
using Microsoft.AspNetCore.Mvc;
using Projeto_MusicHub.Data;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHub_MVC.ViewModels;
using Projeto_MusicHub.Models;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace Projeto_MusicHub_MVC.Controllers
{
    
    public class MusicasController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public MusicasController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // Carrega apenas Músicas para preencher o <select> na View
        private async Task CarregarMusicas()
        {
            ViewBag.Musicas = await _context.Musicas
                .OrderBy(m => m.NomeMusica) 
                .ToListAsync();
        }
        [HttpGet]
        public async Task<IActionResult> Criar()
        {
            var vm = new AdicionarMusicaViewModel();
            await CarregarListasAsync(vm);
            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Criar(AdicionarMusicaViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                var erros = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .Select(x => $"{x.Key}: {string.Join(", ", x.Value!.Errors.Select(e => e.ErrorMessage))}");

                ModelState.AddModelError(string.Empty, "Falha na validação: " + string.Join(" | ", erros));
                await CarregarListasAsync(vm);
                return View(vm);
            }

            string? caminhoCompleto = null;
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                string? caminhoAudio = null;
                if (vm.ArquivoAudio is { Length: > 0 })
                {
                    var pastaAudio = Path.Combine(_environment.WebRootPath, "audio", "musicas");
                    Directory.CreateDirectory(pastaAudio);
                    var nomeArquivo = $"{Guid.NewGuid()}{Path.GetExtension(vm.ArquivoAudio.FileName)}";
                    caminhoCompleto = Path.Combine(pastaAudio, nomeArquivo);
                    await using var stream = new FileStream(caminhoCompleto, FileMode.Create);
                    await vm.ArquivoAudio.CopyToAsync(stream);
                    caminhoAudio = $"audio/musicas/{nomeArquivo}";
                }

                // IgnoreQueryFilters() evita ID duplicado caso existam músicas com Excluido = true
                int proximoIdMusica = (await _context.Musicas.IgnoreQueryFilters().MaxAsync(m => (int?)m.IdMusica) ?? 0) + 1;

                var feat = await _context.Feat.FirstOrDefaultAsync(f => f.IdArtista == vm.IdArtistaPrincipal);
                if (feat == null)
                {
                    int proximoIdFeat = (await _context.Feat.MaxAsync(f => (int?)f.IdFeat) ?? 0) + 1;
                    feat = new Feat
                    {
                        IdFeat = proximoIdFeat,
                        IdArtista = vm.IdArtistaPrincipal
                    };
                    _context.Feat.Add(feat);
                    await _context.SaveChangesAsync();
                }

                var musica = new Musicas
                {
                    IdMusica = proximoIdMusica,
                    NomeMusica = vm.NomeMusica,
                    Genero = vm.Genero,
                    Produtora = vm.Produtora,
                    Compositor = vm.Compositor,
                    DataLancamento = vm.DataLancamento.HasValue ? DateOnly.FromDateTime(vm.DataLancamento.Value) : null,
                    CaminhoAudio = caminhoAudio,
                    Gravadora = vm.Gravadora,
                    ConteudoExplicito = vm.ConteudoExplicito,
                    Excluido = false,
                    IdFeat = feat.IdFeat
                };

                var artistaPrincipal = await _context.Artistas.FindAsync(vm.IdArtistaPrincipal);
                if (artistaPrincipal != null)
                {
                    musica.IdArtista.Add(artistaPrincipal);
                }

                if (vm.IdAlbum.HasValue)
                {
                    var album = await _context.Albuns.FindAsync(vm.IdAlbum.Value);
                    if (album != null)
                    {
                        musica.IdAlbuns.Add(album);
                    }
                }

                _context.Musicas.Add(musica);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Sucesso"] = "Música adicionada com sucesso!";
                return RedirectToAction("Criar");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                if (!string.IsNullOrEmpty(caminhoCompleto) && System.IO.File.Exists(caminhoCompleto))
                {
                    System.IO.File.Delete(caminhoCompleto);
                }

                var detalheErro = ex.InnerException?.Message ?? ex.Message;
                ModelState.AddModelError(string.Empty, $"Erro ao salvar no banco: {detalheErro}");
                await CarregarListasAsync(vm);
                return View(vm);
            }
        }
        private async Task CarregarListasAsync(AdicionarMusicaViewModel vm)
        {
            ViewBag.ListaArtistas = await _context.Artistas
                .OrderBy(a => a.NomeAutor)
                .ToListAsync();

            ViewBag.ListaAlbuns = await _context.Albuns
                .OrderBy(a => a.Nome)
                .ToListAsync();

            vm.Artistas = await _context.Artistas
                .OrderBy(a => a.NomeAutor)
                .Select(a => new SelectListItem
                {
                    Value = a.IdArtista.ToString(),
                    Text = a.NomeAutor
                })
                .ToListAsync();

            vm.Albuns = await _context.Albuns
                .OrderBy(a => a.Nome)
                .Select(a => new SelectListItem
                {
                    Value = a.IdAlbuns.ToString(),
                    Text = a.Nome
                })
                .ToListAsync();
        }

    }
}