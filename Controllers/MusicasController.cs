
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
                await CarregarListasAsync(vm);
                return View(vm);
            }
            string? caminhoAudio = null;
            if (vm.ArquivoAudio is { Length: > 0 })
            {
                var pastaAudio = Path.Combine(_environment.WebRootPath, "audio", "musicas");
                Directory.CreateDirectory(pastaAudio);
                var nomeArquivo = $"{Guid.NewGuid()}{Path.GetExtension(vm.ArquivoAudio.FileName)}";
                var caminhoCompleto = Path.Combine(pastaAudio, nomeArquivo);
                await using var stream = new FileStream(caminhoCompleto, FileMode.Create);
                await vm.ArquivoAudio.CopyToAsync(stream);
                caminhoAudio = $"audio/musicas/{nomeArquivo}";
            }
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                //IdMusica não é IDENTITY no BD por isso a linha abaixo
                int proximoIdMusica = (await _context.Musicas.MaxAsync(m => (int?)m.IdMusica) ?? 0) +1;
                var feat = await _context.Feat.FirstOrDefaultAsync(f => f.IdArtista == vm.IdArtistaPrincipal);
                if (feat == null)
                {
                    int proximoIdFeat = (await _context.Feat.MaxAsync(f => (int?)f.IdFeat) ?? 0) +1;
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
                return RedirectToAction("Index","Home");
            }
            catch
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError(string.Empty, "Ocorreu um erro ao salvar a música.");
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